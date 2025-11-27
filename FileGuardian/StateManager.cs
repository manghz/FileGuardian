using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace FileGuardian
{
    // Clase que guarda y carga los hashes de los archivos monitorizados
    class StateManager
    {
        //Archivo donde se guarda el estado en formato JSON
        private readonly string _stateFile;

        // Diccionario con: Key -> Ruta de archivo, Value -> Hash del archivo
        public Dictionary<string, string> FileHashes { get; private set; } = new();
        //Constructor -> indica qué archivo json usar y lo carga si existe
        public StateManager(string stateFile)
        {
            _stateFile = stateFile;
            Load();
        }

        //Carga el diccionario desde el archivo JSON
        public void Load()
        {
            if (File.Exists(_stateFile))
            {
                string json = File.ReadAllText(_stateFile);

                // Cargar el diccionario desde JSON
                FileHashes = JsonSerializer.Deserialize<Dictionary<string, string>>(json)!;
            }
        }
        // Guarda el diccionario actual en el archivo JSON
        public void Save()
        {
            string json = JsonSerializer.Serialize(FileHashes, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_stateFile, json);
        }
    }
}
