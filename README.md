📁 FileGuardian

FileGuardian es una aplicación de escritorio desarrollada en C# con WPF que permite monitorizar la integridad de archivos en una carpeta seleccionada.
Detecta en tiempo real la creación, modificación y eliminación de archivos mediante el uso de hashes SHA-256, funcionando como un mini Tripwire orientado a seguridad defensiva.

---

🚀 Características

📂 Selección de carpeta a monitorizar

🔍 Monitoreo en tiempo real con FileSystemWatcher

🔐 Cálculo de hashes SHA-256 para cada archivo

📄 Detección de:

Creación de archivos

Modificación de archivos

Eliminación de archivos

🧾 Almacenamiento del estado en state.json

📜 Registro de eventos en log.txt

🖥️ Interfaz gráfica desarrollada en WPF


---

🛠️ Tecnologías utilizadas

C# (.NET)

WPF

FileSystemWatcher

SHA256 (System.Security.Cryptography)

JSON (System.Text.Json)

Visual Studio


---

📦 Estructura del proyecto

```
FileGuardian/
 ├─ FileHasher.cs        // Cálculo de hashes con reintentos
 ├─ StateManager.cs      // Gestión del estado (JSON)
 ├─ MainWindow.xaml      // Interfaz gráfica
 ├─ MainWindow.xaml.cs   // Lógica principal
 ├─ log.txt              // Registro de eventos (se genera al ejecutar)
 └─ state.json           // Estado de archivos (se genera al ejecutar)

```

---

▶️ Cómo usar la aplicación

Ejecuta la aplicación

Pulsa “Seleccionar carpeta”

Elige la carpeta que quieres monitorizar

Pulsa “Iniciar”

Cualquier cambio en los archivos se mostrará en pantalla y se guardará en el log

---


## 📦 Ejecución

1. Clona el repositorio:
   ```
   bash
   https://github.com/manghz/FileGuardian.git
    ```

---

👤 Autor

Desarrollado por Miguel Ángel González Hernández
