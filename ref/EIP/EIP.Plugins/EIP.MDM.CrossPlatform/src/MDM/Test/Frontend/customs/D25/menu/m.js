$(function () {
    $('#sidebar-menu li.group').click(function () {
        $('#sidebar-menu li.group').removeClass('ps-view');

        if ($('#bd').hasClass('ps-nav-md')) {
            if (!$('ul', this).is(':visible')) {
                $('#sidebar-menu li ul').slideUp();
                $('ul', this).slideDown();
            }
        }

        else if ($('ul', this).is(':visible'))
            $('ul', this).slideUp();

        else {
            $('#sidebar-menu li ul').hide();
            $(this).addClass('ps-view');
            $('ul', this).slideDown();
        }
    });

    $('#menu_toggle').click(function () {
        if ($('#bd').hasClass('ps-nav-md')) {
            $('#sidebar-menu li.active-sm').addClass('active');
            $('#sidebar-menu li.active-sm').removeClass('active-sm');
            $('#sidebar-menu li.active ul').show();

        } else {
            if ($('#sidebar-menu li').hasClass('active')) {
                $('#sidebar-menu li.active').addClass('active-sm');
                $('#sidebar-menu li.active').removeClass('active');
                $('#sidebar-menu li ul').hide();
            }
        }
    });
});