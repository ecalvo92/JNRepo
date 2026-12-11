document.querySelectorAll(".btn-atender").forEach(btn => {

    btn.addEventListener("click", () => {

        var id = btn.dataset.id;
        var titulo = btn.dataset.titulo;

        swal.fire({
            title: "Resolver solicitud",
            html: `<p class="text-muted small mb-2">${titulo}</p>`,
            input: 'textarea',
            inputLabel: 'Solución Brindada',
            inputPlaceholder: 'Ingrese la solución brindada',
            inputAttributes: { maxlength: 4000, rows: 6 },
            didOpen: () => swal.getInput().style.height = 'auto',
            showCancelButton: true,
            confirmButtonText: "Guardar",
            cancelButtonText: "Cancelar",
            preConfirm: (solucion) => {
                if (!solucion.trim())
                    swal.showValidationMessage('Debe ingresar la solución brindada');
                return solucion;
            }
        }).then(result => {

            if (!result.isConfirmed)
                return;

            $.post('/Solicitud/ResolverSolicitud',
                {
                    "id": id,
                    "solucion": result.value
                },
                () => {

                    swal.fire({
                        title: "Solicitud Resuelta",
                        icon: "success",
                        timer: 3000,
                        showConfirmButton: false
                    }).then(() => {

                        location.reload();

                    });
                }
            );
        });
    });
});