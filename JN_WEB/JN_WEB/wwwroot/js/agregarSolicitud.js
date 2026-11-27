document.getElementById('inputPDF').addEventListener('change', function () {
    const archivo = this.files[0];
    const preview = document.getElementById('previstaPDF');

    if (archivo) {
        preview.src = URL.createObjectURL(archivo) + '#toolbar=0&navpanes=0&view=FitH';
    }

    preview.classList.toggle('d-none', !archivo);
    document.getElementById('textoPDF').classList.toggle('d-none', !!archivo);
    document.getElementById('cambiarPDF').classList.toggle('d-none', !archivo);
});