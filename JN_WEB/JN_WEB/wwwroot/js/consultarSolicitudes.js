$(document).ready(function () {

    new DataTable("#tablaPrincipal", {
        language: {
            "url": "https://cdn.datatables.net/plug-ins/1.10.25/i18n/Spanish.json"
        }
    })

});

$(document).on("click", ".btn-cancelar", function () {

    var id = $(this).data("id");
    var titulo = $(this).data("titulo");

    swal.fire({
        text: "Desea cancelar la solicitud " + titulo + "?",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "Sí",
        cancelButtonText: "No"
    }).then(function (result) {

        if (!result.isConfirmed)
            return;

        $.ajax({
            method: 'POST',
            url: '/Solicitud/CancelarSolicitud',
            data: {
                "id": id
            },
            dataType: 'json',
            error: function (xhr) {
                if (xhr.status === 401)
                    location.href = '/Home/Login';
            },
            success: function (data) {

                swal.fire({
                    title: "Información",
                    text: data,
                    icon: "info",
                    confirmButtonText: "Aceptar",
                }).then(() => {

                    location.reload();

                });
            }
        })
    });

});