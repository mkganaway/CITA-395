# openCVPoseTracking.py
# based on code taken from: https://www.geeksforgeeks.org/python/python-opencv-capture-video-from-camera/
# and: https://techvidvan.com/tutorials/human-pose-estimation-opencv/
#
#   This program uses OpenCV and MediaPipe to track human poses. MediaPipe can detect x, y, and z (how close/far from the camera) coordinates
#   of landmarks (ex. joints, eyes) in a pose. The following link takes you to an image showing each landmark:
#           https://techvidvan.com/tutorials/wp-content/uploads/sites/2/2021/09/human-pose-estimation-tracking-full-body-landmarks.webp
#   The version of MediaPipe used only supports skeleton detection for one person at a time. If multiple people are in frame,
#   MediaPipe will follow the same person it initially tracked.
#


from gui import *
from timer import *
from osc import *
import cv2
import mediapipe as mp

""" NOTE: This program using a depreciated version of MediaPipe. The current version of MediaPipe is not supported by newer
          versions of Python, and has a less intuitive API. When downloading MediaPipe for this program, download version 0.10.1

    DOWNLOAD INSTRUCTIONS:
          1. Open your Command Prompt (Windows) / Terminal (MacOS)
          2. To install OpenCV globally, type:     pip install opencv-python
          3. To install MediaPipe globally, type:  pip install mediapipe==0.10.14
"""

# create oscout object
oscout = OscOut("localhost", 57110)

oscMessage = None

# OPTIONAL: suppress depreciation warning (warning won't crash your code, it's just annoying)
import warnings
warnings.filterwarnings("ignore", category=UserWarning, module="google.protobuf")

# Open the default camera
cam = cv2.VideoCapture(0)

# video dimensions
width, height = 640, 360 # 16:9 aspect ratio

# keep track of video frames
count = 0

# initialize pose estimator
mpDrawing = mp.solutions.drawing_utils    # used to draw detected landmarks
mpPose = mp.solutions.pose

pose = mpPose.Pose(model_complexity = 1,
                   min_detection_confidence = 0.7,   # initial detection threshold
                   min_tracking_confidence = 0.7 )    # pose tracking threshold



# downsample, flip and convert frames to RGB
def convertFrame( frame ):

    """ NOTE: downsampling and flipping the video frame are optional. Downsampling reduces the amount of data that needs to be processed,
              and flipping the frame is more intuitive for a veiwer. These can be commented out, if desired.
              The frame MUST be converted to RGB format to used MediaPipe.
    """

    # downsample the frame
    downsampledFrame = cv2.resize(frame, (width, height))    

    # flip the frame
    flippedFrame = cv2.flip( downsampledFrame, 1 )

    # convert to RGB format 
    RGB = cv2.cvtColor( flippedFrame, cv2.COLOR_BGR2RGB )

   # NOTE: openCV uses BGR format, so we'll need to remember the frame before color conversion in order to display it later
    return flippedFrame, RGB



import time

turnDelaySec = 0.12  # ~120 ms
timeSinceLastTurn = None
lastTurnDirection = None
hipHeightBuffer = 0.02  # hands slightly above hips won't count


def isAboveHip(palm, hip):

   # do we see the hip?
    if hip.visibility > 0.5:

       # is our hand above the hip?
       condition = palm.y < (hip.y - hipHeightBuffer)

    else:
       # hips are not visible (only see upper body)
       condition = True

    return condition


def checkForPose(rightShoulder, rightPalm, rightHip, leftShoulder, leftPalm, leftHip):
    global oscMessage, timeSinceLastTurn, lastTurnDirection

    # if top of body is not visible, return
    if leftShoulder.visibility <= 0.8 or rightShoulder.visibility <= 0.8:
        oscMessage = None
        timeSinceLastTurn = None
        lastTurnDirection = None
        return

    # check if both hands are visible
    bothVisible = leftPalm.visibility > 0.8 and rightPalm.visibility > 0.8

    # check if hands are above hips
    rightAboveHip = isAboveHip(rightPalm, rightHip)
    leftAboveHip = isAboveHip(leftPalm, leftHip)
    bothAboveHip = rightAboveHip and leftAboveHip

    # check if both hands are extended and above hips
    bothExtended = (
        bothAboveHip
        and leftPalm.z < (leftShoulder.z - 0.25)
        and rightPalm.z < (rightShoulder.z - 0.25)
    )

    # check if right hand is extended and above hip
    rightExtended = ( rightPalm.visibility > 0.8
                      and rightPalm.z < (rightShoulder.z - 0.25)  
                      and rightAboveHip )

    # check if left hand is extended and above hip
    leftExtended = ( leftPalm.visibility > 0.8
                     and leftPalm.z < (leftShoulder.z - 0.25)
                     and leftAboveHip )

    # if both hands are visible and extended, move forward
    if bothVisible and bothExtended:
        oscMessage = "/Forward"
        timeSinceLastTurn = None
        lastTurnDirection = None

    # if both hands are not visible and extended, check if at least one is
    else:
       turnDirection = None

       # if only the right hand is visble and extended, turn right
       if rightExtended and not leftExtended:
           turnDirection = "/Right"

       # if only the left hand is visble and extended, turn left
       elif leftExtended and not rightExtended:
           turnDirection = "/Left"

       # if we don't have a direction to turn, do nothing
       if turnDirection is None:
           oscMessage = None
           timeSinceLastTurn = None
           lastTurnDirection = None

       else:

          # slightly stagger messages to avoid registering incorrect movements
          now = time.monotonic()
          if turnDirection != lastTurnDirection:
              lastTurnDirection = turnDirection
              timeSinceLastTurn = now
              oscMessage = None
              
          elif (now - timeSinceLastTurn) >= turnDelaySec:
              oscMessage = turnDirection

   



def draw():

   global count, oscMessage
   
   # only keep every few frames  (optional, for performance)
   if count % 2 == 0:

      # get the current video frame
      ret, frame = cam.read()

      # downsample, flip, and convert to RGB format (keep a copy in BGR format)
      bgrFrame, rgbFrame = convertFrame( frame )

      # detect current pose
      poseResults = pose.process( rgbFrame )

      # draw current pose onto current frame (note that BGR frame copy is used)
      mpDrawing.draw_landmarks( bgrFrame, poseResults.pose_landmarks,
                                  mpPose.POSE_CONNECTIONS )
      # Display the current frame (note that BGR frame copy is used)
      cv2.imshow('Camera', bgrFrame)

      # move the video away from edge
      cv2.moveWindow('Camera', 500, 50)

      # if we have a pose, get specific landmarks
      if poseResults.pose_landmarks:
         rightShoulder = poseResults.pose_landmarks.landmark[11]  # isolate right shoulder
         leftShoulder  = poseResults.pose_landmarks.landmark[12]  # isolate left shoulder

         rightPalm = poseResults.pose_landmarks.landmark[15]  # isolate right palm 
         leftPalm  = poseResults.pose_landmarks.landmark[16]  # isolate left palm

         rightHip = poseResults.pose_landmarks.landmark[23]  # isolate right hip
         leftHip  = poseResults.pose_landmarks.landmark[24]  # isolate left hip  

         checkForPose( rightShoulder, rightPalm, rightHip, leftShoulder, leftPalm, leftHip )

      
   if oscMessage is not None:
      oscout.sendMessage(oscMessage)
      #print(oscMessage)

   # requrired to display video
   cv2.waitKey(1)

   # keep track of which frame we're on
   count += 1

# show video with pose tracking
automate( draw )




# show video with pose tracking
automate( draw )



