$("#email").on("blur", function () {
    const email = $("#email").val();
    $.get(`/account/EmailExists?email=${email}`, function (obj) {
        if (!obj.emailExists) {
            $("#sign-up").prop('disabled', false);
        }
    })

})