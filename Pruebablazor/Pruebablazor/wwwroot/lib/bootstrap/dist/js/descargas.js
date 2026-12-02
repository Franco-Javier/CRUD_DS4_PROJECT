window.descargarArchivo = (nombreArchivo, contenidoBase64, tipoMime) => {
    const link = document.createElement('a');
    link.download = nombreArchivo;
    link.href = `data:${tipoMime};base64,${contenidoBase64}`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
window.cerrarMenuMovil = () => {
    const toggler = document.querySelector('.navbar-toggler');
    if (toggler instanceof HTMLElement) {
        toggler.click();
    }
};