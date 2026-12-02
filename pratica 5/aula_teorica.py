import pyopencl as cl
import tkinter as tk
from tkinter import messagebox

# Criar uma função para mostrar janelas com tkinter
def showMessageBox(title, message):
    root = tk.Tk()
    root.withdraw()  # Oculta a janela principal
    messagebox.showinfo(title, message)
    root.destroy()

# Obter plataformas OpenCL
platforms = cl.get_platforms()

for platform in platforms:
    name = platform.get_info(cl.platform_info.NAME)
    vendor = platform.get_info(cl.platform_info.VENDOR)
    version = platform.get_info(cl.platform_info.VERSION)
    displayStr = f"Name: {name}\nVendor: {vendor}\nVersion: {version}\n"
    
    # Mostrar informações da plataforma
    showMessageBox(title="Platform Info", message=displayStr)

    # Obter dispositivos da plataforma
    devices = platform.get_devices()

    for device in devices:
        displayStr = "VENDOR: " + device.get_info(cl.device_info.VENDOR)
        displayStr += "\nNAME: " + device.get_info(cl.device_info.NAME)
        displayStr += "\nMAX_COMPUTE_UNITS: " + str(device.get_info(cl.device_info.MAX_COMPUTE_UNITS))
        displayStr += "\nMAX_WORK_ITEM_DIMENSIONS: " + str(device.get_info(cl.device_info.MAX_WORK_ITEM_DIMENSIONS))
        displayStr += "\nMAX_WORK_ITEM_SIZES: " + str(device.get_info(cl.device_info.MAX_WORK_ITEM_SIZES))
        displayStr += "\nMAX_WORK_GROUP_SIZE: " + str(device.get_info(cl.device_info.MAX_WORK_GROUP_SIZE))
        displayStr += "\nMAX_CONSTANT_ARGS: " + str(device.get_info(cl.device_info.MAX_CONSTANT_ARGS))
        displayStr += "\nIMAGE_SUPPORT: " + str(device.get_info(cl.device_info.IMAGE_SUPPORT))
        displayStr += "\nIMAGE2D_MAX_WIDTH: " + str(device.get_info(cl.device_info.IMAGE2D_MAX_WIDTH))
        displayStr += "\nIMAGE2D_MAX_HEIGHT: " + str(device.get_info(cl.device_info.IMAGE2D_MAX_HEIGHT))
        displayStr += "\nLOCAL_MEM_SIZE: " + str(device.get_info(cl.device_info.LOCAL_MEM_SIZE))
        displayStr += "\nPREFERRED_WORK_GROUP_SIZE_MULTIPLE: " + str(device.get_info(cl.device_info.PREFERRED_WORK_GROUP_SIZE_MULTIPLE))
        
        # Mostrar informações do dispositivo
        showMessageBox(title="Device Info", message=displayStr)
