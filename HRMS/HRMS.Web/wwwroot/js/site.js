$(document).ready(function() {
    // Initialize tooltips
    $('[data-bs-toggle="tooltip"]').tooltip();
    
    // Initialize popovers
    $('[data-bs-toggle="popover"]').popover();
    
    // Auto-dismiss alerts after 5 seconds
    setTimeout(function() {
        $('.alert').alert('close');
    }, 5000);
    
    // Form submission loading state
    $('form').submit(function() {
        var submitBtn = $(this).find('button[type="submit"]');
        if (submitBtn.length > 0) {
            submitBtn.prop('disabled', true);
            submitBtn.html(
                '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Processing...'
            );
        }
    });
    
    // Date pickers
    $('.datepicker').each(function() {
        $(this).attr('type', 'date');
    });
    
    // Time pickers
    $('.timepicker').each(function() {
        $(this).attr('type', 'time');
    });
    
    // Toggle sidebar on mobile
    $('.navbar-toggler').click(function() {
        $('#sidebar').toggleClass('show');
    });
    
    // Close sidebar when clicking outside on mobile
    $(document).click(function(event) {
        if ($(window).width() < 768) {
            var sidebar = $('#sidebar');
            var toggle = $('.navbar-toggler');
            if (!sidebar.is(event.target) && sidebar.has(event.target).length === 0 && 
                !toggle.is(event.target) && toggle.has(event.target).length === 0) {
                sidebar.removeClass('show');
            }
        }
    });
    
    // Active menu highlighting
    var currentPath = window.location.pathname;
    $('#sidebar .nav-link').each(function() {
        var linkPath = $(this).attr('href');
        if (currentPath === linkPath || currentPath.startsWith(linkPath + '/')) {
            $(this).addClass('active');
        }
    });
});

// Leave Management Functions
function approveLeave(leaveRequestId, decision) {
    if (!confirm('Are you sure you want to ' + decision + ' this leave request?')) {
        return;
    }
    
    $.post('/Leave/ApproveLeave', {
        leaveRequestId: leaveRequestId,
        decision: decision,
        __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
    }, function() {
        location.reload();
    }).fail(function() {
        alert('Error processing request. Please try again.');
    });
}

function submitLeaveRequest() {
    var form = $('#leave-request-form');
    if (form.length > 0) {
        var startDate = new Date($('input[name="StartDate"]').val());
        var endDate = new Date($('input[name="EndDate"]').val());
        
        if (startDate > endDate) {
            alert('End date must be after start date.');
            return false;
        }
        
        var duration = Math.floor((endDate - startDate) / (1000 * 60 * 60 * 24)) + 1;
        
        if (duration > 30) {
            if (!confirm('You are requesting leave for ' + duration + ' days. Are you sure?')) {
                return false;
            }
        }
        
        form.submit();
    }
}

function updateMissionStatus(missionId, status) {
    $.post('/Mission/UpdateStatus', {
        missionId: missionId,
        status: status,
        __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
    }, function() {
        location.reload();
    }).fail(function() {
        alert('Error updating mission status. Please try again.');
    });
}

// Profile image preview
function previewImage(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function(e) {
            $('#profileImagePreview').attr('src', e.target.result).show();
        }
        reader.readAsDataURL(input.files[0]);
    }
}

// Calculate leave duration
function calculateLeaveDuration() {
    var startDate = new Date($('input[name="StartDate"]').val());
    var endDate = new Date($('input[name="EndDate"]').val());
    
    if (startDate && endDate && startDate <= endDate) {
        var duration = Math.floor((endDate - startDate) / (1000 * 60 * 60 * 24)) + 1;
        $('#durationDisplay').text(duration + ' day' + (duration !== 1 ? 's' : ''));
    }
}

// Initialize date calculations
$(function() {
    $('input[name="StartDate"], input[name="EndDate"]').change(calculateLeaveDuration);
});