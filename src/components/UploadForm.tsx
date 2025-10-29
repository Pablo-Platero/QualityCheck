import React, { useState } from "react";
import { api } from "../api";

export interface UploadSummary {
  fileName: string;
  total: number;
  valid: number;
  invalid: number;
  uploadId: number;
}

interface Props {
  onUploaded: (summary: UploadSummary) => void;
}

const UploadForm: React.FC<Props> = ({ onUploaded }) => {
  const [file, setFile] = useState<File | null>(null);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const handleUpload = async () => {
    if (!file) {
      setMessage("⚠️ Selecciona un archivo CSV antes de subir.");
      return;
    }

    setLoading(true);
    setMessage("");

    try {
      const form = new FormData();
      form.append("file", file);

      // usamos el api.ts con HTTP
      const response = await api.post("/uploads", form, {
        headers: { "Content-Type": "multipart/form-data" },
      });

      //  Extraigo datos 
      const data = response.data;

      onUploaded({
        fileName: file.name,
        total: data.resumen.total,
        valid: data.resumen.valid,
        invalid: data.resumen.invalid,
        uploadId: data.uploadId,
      });

      setMessage(" Archivo subido correctamente.");
    } catch (error: any) {
      console.error(error);
      setMessage("❌ Error al subir el archivo.");
    } finally {
      setLoading(false);
    }
  };

  return (
    
    <div className="upload-form card">
      <h2>Subir archivo CSV</h2>
      <input
        type="file"
        accept=".csv"
        onChange={(e) => setFile(e.target.files?.[0] ?? null)}
      />
      <button onClick={handleUpload} disabled={loading}>
        {loading ? "Subiendo..." : "Subir"}
      </button>
      {message && <p className="message">{message}</p>}
    </div>
  );
};

export default UploadForm;
