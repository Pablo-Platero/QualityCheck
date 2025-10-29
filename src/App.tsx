import React, { useState } from "react";
import UploadForm, { UploadSummary } from "./components/UploadForm";
import QualityReport from "./components/QualityReport";
import StatsChart from "./components/StatsChart";
import "./App.css";

export default function App() {
  const [summary, setSummary] = useState<UploadSummary | null>(null);

  return (
    <div className="main-container">
      <header className="app-header">
        <h1>QualityCheck</h1>
        <p>Analiza tus archivos CSV</p>
      </header>

      <section className="upload-section">
        <UploadForm onUploaded={setSummary} />
      </section>

      {summary && (
        <>
          <section className="stats-section">
            <StatsChart valid={summary.valid} invalid={summary.invalid} />
            <div className="card summary-card">
              <h2>Resumen del Archivo</h2>
              <p><b>Archivo:</b> {summary.fileName}</p>
              <p><b>Total:</b> {summary.total}</p>
              <p><b>Válidos:</b> {summary.valid}</p>
              <p><b>Inválidos:</b> {summary.invalid}</p>
              <p><b>carga:</b> {summary.uploadId}</p>
            </div>
          </section>

          <section className="report-section">
            <QualityReport uploadId={summary.uploadId} />
          </section>
        </>
      )}
    </div>
  );
}
