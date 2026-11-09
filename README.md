# CITA-395 - "Another Call to Action"

## Created By:
- Anna Delinger
- Mila Ganaway
- Densel Aquino

## Description:

"Another Call to Action" is a first-person, user-interactive game that is mapped through the tracking of body movement and gestures. A virtual experience where there is a world of different areas that can be freely traversed by the user/player, one that is completely interactive. Creates a space where the player can uncover the unsettling world devoid of any human life and the reasons things exist in that reality. The player will find the remains of civilization and artifacts warning of the effects humans have on the environment, as well as failed calls to action intended to inspire change. The player experiences the power of nature and the overwhelming sense of self-preservation.

## What is needed to run:
- Unity Hub
- Unity (Preferably any 2022 version)
- PythonMusic downloaded via PIP (Through Terminal)
  -  pip install opencv-python
  -  pip install mediapipe==0.10.14
 
## How to run the project

1. When the project has been downloaded locally, open the Unity Hub application
   
2. In the Unity Hub application, at the top of the screen, go to the Projects area

3. Within the Projects area, look for the "Add" button, click on it, and press "Add project from disk."
   
4. Find the location where you put the project and open it in Unity.

5. You should then be able to run the Unity project and open it.
   
6. When the project is open, look at the left side and look for "Assets", then click on the "Scenes" folder and double-click on "First Level". The scene should show an empty plane with a random floating cube.

7. Now, open up PythonMusic and run the Python file "_anotherCallToActionPoseTracking.py".
   
8. In Unity, look for the hierarchy (Usually on the left side of the screen). Inside the hierarchy, look for "OSCManager".
   
9. Click on the "OSCManager" and find the Inspector (Usually on the right side of the screen).

10. Now, looking at the Inspector, there is a specific script and OSC Receiver. With this, refer to the documentation for the configs below in this Google Document.
    - Follow the steps in this link:
    - https://docs.google.com/document/d/1mGGjy52SC66RLSdZ3m_hqmjjKlyDq1sIa57ABGZ-z5A/edit?tab=t.3htrx29in8zf

11. When config setup is complete, run the PythonMusic file and Unity project simultaneously (Play button at the top)

12. The user should then be able to do gestures (Refer to the documentation in the Python File) to move around the player object.

## **Quick Steps for peer collaboration:**

1. The user must clone the repository using the GitHub Desktop application.
   
2. Clone the repository to a familiar location within your local files.

3. Now open Unity Hub, and when it opens, go to the Projects area of the application.

4. Within the Projects area, look for the "Add" button, click on it, and press "Add project from disk."
   
5. Find the location where you put the repository and open that repository in Unity.
   
6. The project should then appear on the page, and the user can now open the project. 
