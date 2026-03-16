$(document).ready(function () {
    // Add hover effect to thumbnails
    $('.thumbnail-img').hover(
        function () {
            $(this).css({
                'transform': 'translateY(-5px)',
                'box-shadow': '0 8px 20px rgba(0, 0, 0, 0.15)',
                'border': '2px solid #f15d30'
            });
        },
        function () {
            $(this).css({
                'transform': 'translateY(0)',
                'box-shadow': 'none',
                'border': '2px solid transparent'
            });
        }
    );

    // Star rating functionality
    $('.star-rating i').click(function () {
        let rating = $(this).data('value');
        $('#reviewerRating').val(rating);
        $('.star-rating i').removeClass('selected');
        $(this).addClass('selected');
        $(this).prevAll().addClass('selected');
    });
});