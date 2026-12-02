import cv2 as cv
import ImageHough as ih

ih.ShowVideo("C:/Users\guibe\Documents\TAPDI\pratica 4\Aula 4 - files/aula4-video.mp4")

# cap = cv.VideoCapture("C:/Users\guibe\Documents\TAPDI\pratica 4\Aula 4 - files\aula4-video.mp4")
# if not cap.isOpened():
#     print("Cannot open camera")
#     exit()
# while True:
#     # Capture frame-by-frame
#     ret, frame = cap.read()

#     # if frame is read correctly ret is True
#     if not ret:
#         print("Can't receive frame (stream end?). Exiting ...")
#         break
#     # Our operations on the frame come here
#     gray = cv.cvtColor(frame, cv.COLOR_BGR2GRAY)
#     # Display the resulting frame
#     cv.imshow('frame', gray)
#     if cv.waitKey(1) == ord('q'):
#         break

# # When everything done, release the capture
# cap.release()
# cv.destroyAllWindows()