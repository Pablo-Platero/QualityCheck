import React from "react";
import { Doughnut } from "react-chartjs-2";
import { Chart as ChartJS, ArcElement, Tooltip, Legend } from "chart.js";
ChartJS.register(ArcElement, Tooltip, Legend);

export default function StatsChart({ valid, invalid }:{ valid:number; invalid:number }) {
  const data = {
    labels: ["Válidos", "Inválidos"],
    datasets: [
      {
        data: [valid, invalid],
        backgroundColor: ["#22c55e", "#ef4444"],//agrego colores al grafico verde=validos  rojo=invalidos
        borderWidth: 1,
      },
    ],
  };
  //grafico
  return (
    <div className="card chart-card">
      <h2>Resultados</h2>
      <Doughnut data={data} />
    </div>
  );
}
