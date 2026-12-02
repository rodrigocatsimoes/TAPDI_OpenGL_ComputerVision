import cv2 as cv
import numpy as np
import tensorflow as tf
import tf2onnx
import os

# ==========================================
# 1. PREPARAR DADOS E TREINAR (Keras)
# ==========================================
print("--- A treinar Modelo ---")
mnist = tf.keras.datasets.mnist
(x_train, y_train), (x_test, y_test) = mnist.load_data()

# Normalizar
x_train = x_train.reshape(-1, 28, 28, 1).astype('float32') / 255.0
x_test = x_test.reshape(-1, 28, 28, 1).astype('float32') / 255.0

# Modelo
model = tf.keras.models.Sequential([
    tf.keras.layers.Conv2D(32, 3, activation="relu", input_shape=(28, 28, 1)),
    tf.keras.layers.MaxPooling2D(),
    tf.keras.layers.Flatten(),
    tf.keras.layers.Dense(128, activation='relu'),
    tf.keras.layers.Dropout(0.2),
    tf.keras.layers.Dense(10, activation='softmax')
])

model.compile(optimizer='adam', loss='sparse_categorical_crossentropy', metrics=['accuracy'])
model.fit(x_train, y_train, epochs=2) # 2 epochs chegam para teste

# ==========================================
# 2. SALVAR EM FORMATO ONNX (A Solução)
# ==========================================
print("\n--- A exportar para ONNX ---")
output_path = "modelo_digits.onnx"

# Definir a assinatura da entrada (Batch dinâmico ou fixo em 1, 28x28, 1 canal)
spec = (tf.TensorSpec((None, 28, 28, 1), tf.float32, name="input"),)

# Converter Keras -> ONNX
model_proto, _ = tf2onnx.convert.from_keras(model, input_signature=spec, opset=13, output_path=output_path)
print(f"Modelo salvo com sucesso: {output_path}")

# ==========================================
# 3. TESTAR COM OPENCV
# ==========================================
print("\n--- A testar inferência com OpenCV ---")

# Verificar se o ficheiro existe
if not os.path.exists(output_path):
    print("ERRO: Ficheiro ONNX não encontrado.")
    exit()

# Carregar rede ONNX
net = cv.dnn.readNetFromONNX(output_path)

# Preparar imagem de teste (usar a primeira do set de teste)
test_img = (x_test[0] * 255).astype(np.uint8)

# Blob do OpenCV
blob = cv.dnn.blobFromImage(
    test_img, 
    scalefactor=1.0/255.0, 
    size=(28, 28), 
    mean=(0, 0, 0), 
    swapRB=False, 
    crop=False
)

net.setInpu (blob)
detections = net.forward()

# Resultados
print(f"\nProbabilidades: \n{detections}")
prediction = np.argmax(detections)
actual_label = y_test[0]

print(f"\nPredição: {prediction}")
print(f"Real: {actual_label}")

if prediction == actual_label:
    print("Sucesso!")
else:
    print("Falhou.")