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


# provide wiggle-room for movememt
wiggleRoom = 10

# remember hand positions
prevRightX = None
prevLeftX  = None

rightCounter = 0
leftCounter = 0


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



# check for forward movement
def checkToGoForward(leftThumb, rightThumb, rightShoulder):

   # are the palms visible?
   if leftThumb.visibility > 0.8 and rightThumb.visibility > 0.8:

      # check if we're in the position to move forward
      if leftThumb.z < (rightShoulder.z - 0.7) and rightThumb.z < (rightShoulder.z - 0.7):

         # if movement exists, send it!
         oscout.sendMessage("/Forward")
         print("Forward")



# check for right movement
def checkToGoRight(rightThumb, rightShoulder):

   global prevRightX, rightCounter
   
   # are the palms visible?
   if rightThumb.visibility > 0.8:

      # is the palm extended?
      if rightThumb.z < (rightShoulder.z - 0.7):
         
         # check for a rightward trajectory
         if prevRightX != None:

            if rightThumb.x > prevRightX:

               rightCounter += 1

            else:
               rightCounter = 0

      else:
         rightCounter = 0

   else:
      rightCounter = 0

      
   if rightCounter >= 5:
      
      # if movement exists, send it!
      oscout.sendMessage("/Right")
      print("Right")


   prevRightX = rightThumb.x


# check for left movement
def checkToGoLeft(leftThumb, rightShoulder):

   global prevLeftX, leftCounter
   
   # are the palms visible?
   if leftThumb.visibility > 0.8:

      # is the palm extended?
      if leftThumb.z < (rightShoulder.z - 0.7):
         
         # check for a leftward trajectory
         if prevLeftX != None:

            if leftThumb.x < prevLeftX:

               leftCounter += 1

            else:
               leftCounter = 0

      else:
         leftCounter = 0

   else:
      leftCounter = 0
      

   if leftCounter >= 5:
      oscout.sendMessage("/Left")
      print("Left")



   prevLeftX = leftThumb.x



def draw():

   global count
   
   # only keep every few frames  (optional, for performance)
   if count % 5 == 0:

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
      cv2.moveWindow('Camera', 100, 100)

      # if we have a pose, get specific landmarks
      if poseResults.pose_landmarks:
         rightShoulder = poseResults.pose_landmarks.landmark[12]  # isolate right shoulder

         rightThumb = poseResults.pose_landmarks.landmark[22]  # isolate right thumb (flipped for our view)
         leftThumb  = poseResults.pose_landmarks.landmark[21]  # isolate left thumb (flipped for our view)

         checkToGoForward(rightThumb, leftThumb, rightShoulder)

         checkToGoRight(rightThumb, rightShoulder)
         checkToGoLeft(leftThumb, rightShoulder)

      # requrired to display video
      cv2.waitKey(1)

   # keep track of which frame we're on
   count += 1

# show video with pose tracking
automate( draw )



