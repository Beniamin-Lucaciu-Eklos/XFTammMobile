/** ******  upload  *********************** **/
function uploadChange(c, v, e) {
    var up = document.getElementById(c);
    var vl = document.getElementById(v);
    vl.value = up.value;

    if (e != '') {
        var er = document.getElementById(e);
        er.style.display = 'none';
    }
}

function EIPUpload(b, p) {
    $(b).attr('disabled', 'disabled');
    $(p).show();
    return;
}

/** ******  tooltip  *********************** **/
$(function () {
    $('[data-toggle="tooltip"]').tooltip()
});

