import React, { useState } from "react";

const UploadCsv: React.FC = () => {
  const [file, setFile] = useState<File | null>(null);
  const [message, setMessage] = useState<string>("");

  const handleUpload = async () => {
    if (!file) {
      setMessage("⚠️ Por favor selecciona un archivo CSV.");
      return;
    }

    try {
      const form = new FormData();
      form.append("file", file); 
      //Fetch
      const res = await fetch("https://localhost:5001/api/uploads", {
        method: "POST",
        body: form, 
      });

      const data = await res.json().catch(() => ({}));
      //validacion de carga de archivo CSV 
      if (res.ok) {
        setMessage(`✅ Archivo subido correctamente. ID: ${data.uploadId}`);
        console.log("Resumen:", data.resumen);
      } else {
        setMessage("❌ Error al subir el archivo.");
      }
    } catch (err) {
      console.error(err);
      setMessage("❌ Error al conectar con el servidor.");
    }
  };

  return (
    //Vista donde se ubica la subida del archivo
    <div style={{ textAlign: "center", marginTop: "50px" }}>
      <h2>Subir archivo CSV</h2>
      <input
        type="file"
        accept=".csv"
        onChange={(e) => setFile(e.target.files?.[0] ?? null)}
        style={{ margin: "10px" }}
      />
      <button onClick={handleUpload}>Subir</button>
      <p>{message}</p>
    </div>
  );
};

export default UploadCsv;
