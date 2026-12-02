import cv2
import imageOpticalFlow as of

def getFaceBox( frame, conf_threshold=0.7):
    frameOpencvDnn = frame.copy()
    frameHeight = frameOpencvDnn.shape[0]
    frameWidth = frameOpencvDnn.shape[1]

    # Open DNN model
    modelFile = "pratica 9/aula 10-images+files\models\opencv_face_detector_uint8.pb"
    configFile = "pratica 9/aula 10-images+files\models\opencv_face_detector.pbtxt"
    net = cv2.dnn.readNetFromTensorflow(modelFile, configFile)

    # prepare for DNN
    blob = cv2.dnn.blobFromImage(frameOpencvDnn,
    scalefactor=1.0,
    size=(500, 500),
    mean= [104, 117, 123],
    swapRB=False,
    crop=False)

    #set image as DNN input
    net.setInput(blob)

    #get Output
    detections = net.forward()
    bboxes = []
    for i in range(detections.shape[2]):
        confidence = detections[0, 0, i, 2]
        if confidence > conf_threshold:
            x1 = int(detections[0, 0, i, 3] * frameWidth)
            y1 = int(detections[0, 0, i, 4] * frameHeight)
            x2 = int(detections[0, 0, i, 5] * frameWidth)
            y2 = int(detections[0, 0, i, 6] * frameHeight)
            bboxes.append([x1, y1, x2, y2])
            cv2.rectangle(frameOpencvDnn, (x1, y1), (x2, y2), (0, 255, 0),int(round(frameHeight/150)), 8)
    return frameOpencvDnn, bboxes

def getAgeGender(frame,bboxes):

    ageList = ['(0-2)', '(4-6)', '(8-12)', '(15-20)', '(25-32)', '(38-43)', '(48-53)', '(60-100)']
    genderList = ['Male', 'Female']


    frameOpencvDnn = frame.copy()

    modelFile_gender = "pratica 9/aula 10-images+files\models\gender_net.caffemodel"
    configFile_gender = "pratica 9/aula 10-images+files\models\gender_deploy.prototxt"
    net_gender = cv2.dnn.readNet(modelFile_gender, configFile_gender)
    
    modelFile_age = "pratica 9/aula 10-images+files\models/age_net.caffemodel"
    configFile_age = "pratica 9/aula 10-images+files\models/age_deploy.prototxt"
    net_age = cv2.dnn.readNet(modelFile_age, configFile_age)

    for caras in bboxes:
        imagem_recortada = frameOpencvDnn[caras[1]:caras[3],caras[0]:caras[2]]

        # prepare for DNN
        blob = cv2.dnn.blobFromImage(imagem_recortada,
        scalefactor=1.0,
        size=(227, 227),
        mean= [104, 117, 123],
        swapRB=False,
        crop=False)

        #set image as DNN input
        net_gender.setInput(blob)
        net_age.setInput(blob)

        # --- Prever Género ---
        net_gender.setInput(blob)
        genderPreds = net_gender.forward()
        # argmax pega no índice com maior probabilidade
        gender = genderList[genderPreds[0].argmax()]
        age_info = net_age.forward()

        # --- Prever Idade ---
        net_age.setInput(blob)
        agePreds = net_age.forward()
        age = ageList[agePreds[0].argmax()]

        # --- 2. Preparar o Texto e Estilo ---
        texto_final = f"{gender}, {age}"

        # Definições da fonte
        font = cv2.FONT_HERSHEY_SIMPLEX
        font_scale = 0.8
        font_color = (255, 255, 255) # Branco (formato BGR)
        thickness = 2

        x, y = caras[0], caras[1]
        pos_x = x
        pos_y = y - 50

        cv2.putText(frameOpencvDnn, 
            texto_final, 
            (pos_x, pos_y), 
            font, 
            font_scale, 
            font_color, 
            thickness, 
            cv2.LINE_AA)
    
    return frameOpencvDnn

# cap = cv2.VideoCapture(0) # '0' geralmente é a webcam integrada. Tente '1' se tiver uma externa.

# if not cap.isOpened():
#     print("Não foi possível abrir a webcam")
#     exit()

# print("Iniciando vídeo... Pressione 'q' para sair.")

# Ler o frame atual
# hasFrame, frame = cap.read()
# if not hasFrame:
#     break
frame = cv2.imread("pratica 8/faces (1).jpg")
if frame is None:
    print("Nao abriu")
# Chamar a função de detecção passando a 'net' já carregada
frame_result, bboxes = getFaceBox(frame)
frame_resul2 = getAgeGender(frame_result, bboxes)
print(bboxes)

# Mostrar o resultado
cv2.imshow("Detecao Facial - Imagem", frame_resul2)
cv2.waitKey(0)
# # Sair se pressionar 'q'
# if cv2.waitKey(1) & 0xFF == ord('q'):
#     break

# # Limpar memória e fechar janelas
# cap.release()
cv2.destroyAllWindows()
