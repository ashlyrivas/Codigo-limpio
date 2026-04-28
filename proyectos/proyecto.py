# Sitúate en la carpeta del proyecto (ej: C:Proyecto
cd C:\ruta\a\tu\carpeta    # adapta la ruta

# Crear entorno virtual llamado "venv"
python -m venv venv

# Activarlo
.\venv\Scripts\Activate.ps1
# Si recibes error por política de ejecución, usa:
# Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
# y vuelve a activar
