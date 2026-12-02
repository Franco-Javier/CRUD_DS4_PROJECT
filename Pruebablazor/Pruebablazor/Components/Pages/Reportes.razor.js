// JavaScript for Reportes component
export function descargarArchivo(nombreArchivo, contenidoBase64, tipoMime) {
    const link = document.createElement("a");
    link.download = nombreArchivo;
    link.href = `data:${tipoMime};base64,${contenidoBase64}`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}
async function cargarLibreriaPdf() {
    if (window.jspdf && window.jspdf.jsPDF) {
        return window.jspdf.jsPDF;
    }

    await new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = "https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js";
        script.onload = resolve;
        script.onerror = reject;
        document.head.appendChild(script);
    });

    await new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = "https://cdnjs.cloudflare.com/ajax/libs/jspdf-autotable/3.8.2/jspdf.plugin.autotable.min.js";
        script.onload = resolve;
        script.onerror = reject;
        document.head.appendChild(script);
    });

    return window.jspdf.jsPDF;
}

export async function descargarPdfTabla(datosReporte) {
    const jsPDF = await cargarLibreriaPdf();
    const doc = new jsPDF({
        orientation: "portrait",
        unit: "mm",
        format: "letter"
    });

    // Encabezado del reporte
    doc.setFillColor(33, 37, 41); // Gris oscuro Bootstrap (#212529)
    doc.rect(0, 0, 216, 28, "F");

    doc.setTextColor(255, 255, 255);
    doc.setFont("helvetica", "bold");
    doc.setFontSize(16);
    doc.text("REPORTE DE PERSONAS REGISTRADAS", 14, 13);

    doc.setFont("helvetica", "normal");
    doc.setFontSize(10);
    doc.text(`Nodo Origen: ${datosReporte.nodo} (${datosReporte.endpoint})`, 14, 21);

    // Bloque de resumen
    doc.setTextColor(50, 50, 50);
    doc.setFontSize(10);
    doc.text(`Fecha de generación: ${datosReporte.fechaGeneracion}`, 14, 36);
    doc.text(`Total de registros: ${datosReporte.totalRegistros}`, 14, 42);
    doc.text(`Edad promedio: ${datosReporte.edadPromedio} años`, 110, 42);

    // Tabla formateada
    const columnas = ["ID", "Nombre Completo", "Edad (años)"];
    const filas = datosReporte.registros.map(p => [
        p.id,
        p.name,
        p.age
    ]);

    doc.autoTable({
        startY: 48,
        head: [columnas],
        body: filas,
        theme: "grid",
        headStyles: {
            fillColor: [33, 37, 41],
            textColor: [255, 255, 255],
            fontStyle: "bold",
            halign: "center"
        },
        columnStyles: {
            0: { halign: "center", cellWidth: 25 },
            1: { halign: "left" },
            2: { halign: "center", cellWidth: 35 }
        },
        alternateRowStyles: {
            fillColor: [248, 249, 250]
        },
        styles: {
            font: "helvetica",
            fontSize: 10,
            cellPadding: 4
        },
        didDrawPage: function (data) {
            const totalPaginas = doc.internal.getNumberOfPages();
            doc.setFontSize(9);
            doc.setTextColor(130);
            doc.text(
                `Página ${data.pageNumber} de ${totalPaginas}`,
                doc.internal.pageSize.getWidth() - 35,
                doc.internal.pageSize.getHeight() - 10
            );
        }
    });

    doc.save(datosReporte.nombreArchivo);
}