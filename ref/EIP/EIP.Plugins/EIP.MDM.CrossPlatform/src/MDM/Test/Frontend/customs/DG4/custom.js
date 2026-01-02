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

$(function () {
    $('#menu_toggle').click(function () {
        if ($('#bd').hasClass('ps-nav-md')) {
            document.cookie = "sidebar=ps-nav-sm; expires=Fri, 31 Dec 9999 23:59:59 GMT; path=/";
            $('#bd').removeClass('ps-nav-md');
            $('#bd').addClass('ps-nav-sm');

        } else {
            document.cookie = "sidebar=ps-nav-md; expires=Fri, 31 Dec 9999 23:59:59 GMT; path=/";
            $('#bd').removeClass('ps-nav-sm');
            $('#bd').addClass('ps-nav-md');
        }
    });
});

function EIPUpload(b, p, v) {
    $(b).attr('disabled', 'disabled');
    $(v).hide();
    $(p).show();
    return;
}

function ShowWait(p) {
    $(p).show();
    return;
}

/** ******  tooltip  *********************** **/
$(function () {
    $('[data-toggle="tooltip"]').tooltip()
});

