
import React, { useEffect, useState } from "react";
import { api } from "../api";

type RecordError = {
  field: string;
  message: string;
};

type RecordItem = {
  id: number;
  lote: string | null;
  fecha: string;       
  cantidad: number;
  defectos: number;
  valid: boolean;
  errors: RecordError[];
};

type ReportResponse = {
  records: RecordItem[];
};

export default function QualityReport({ uploadId }: { uploadId: number }) {
  const [data, setData] = useState<RecordItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [msg, setMsg] = useState<string>("");

  useEffect(() => {
    const fetchReport = async () => {
      setLoading(true);
      setMsg("");
      // Llamo a la API tipando la respuesta para tener autocompletado/seguridad
      try {
        const { data } = await api.get<ReportResponse>(`/uploads/${uploadId}/report`);
        setData(data.records || []);
      } catch (err) {
        console.error(err);
        setMsg("❌ No se pudo cargar el reporte.");
      } finally {
        setLoading(false);
      }
    };
    if (uploadId) fetchReport();
  }, [uploadId]);


  
  /**
   * Convierte una fecha ISO en una cadena local 
   * Si no es una fecha valida retorno el valor original para evitar romper la UI.
   */
  const formatDate = (iso: string) => {
    
    const d = new Date(iso);
    return isNaN(d.getTime()) ? iso : d.toLocaleString();
  };

  return (
    <div className="card report-card">
      <h2 >Reporte</h2>
         {/* carga de csv */}
      {loading && <p>Cargando reporte…</p>}
      {/* Mensaje de error o informativo */}
      {msg && <p className="message">{msg}</p>}
       {/*Estado vacio */}
      {!loading && !msg && data.length === 0 && (
        <p>No hay registros para mostrar.</p>
      )}


       {/* Tabla con datos */}
      {!loading && data.length > 0 && (
        <div className="table-wrapper">
          <table className="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Lote</th>
                <th>Fecha</th>
                <th>Cantidad</th>
                <th>Defectos</th>
                <th>Válido</th>
                <th>Errores</th>
              </tr>
            </thead>
            <tbody>
               {/*  Aplico una clase para diferenciar filas correctas vs con errores*/}
              {data.map((r) => (
                <tr key={r.id} className={r.valid ? "row-ok" : "row-error"}>
                  <td>{r.id}</td>
                  <td>{r.lote ?? "-"}</td>
                  <td>{formatDate(r.fecha)}</td>
                  <td>{r.cantidad}</td>
                  <td>{r.defectos}</td>
                  <td>{r.valid ? "Sí" : "No"}</td>
                  <td>
                    {r.errors && r.errors.length > 0 ? (
                      <ul className="errors-list">
                        {r.errors.map((e, idx) => (
                          <li key={idx}>
                            <b>{e.field}:</b> {e.message}
                          </li>
                        ))}
                      </ul>
                    ) : (
                      "-"
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
