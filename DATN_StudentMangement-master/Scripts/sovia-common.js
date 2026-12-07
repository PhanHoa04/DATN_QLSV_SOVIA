/* Mã JavaScript dùng chung cho các trang của SOVIA. */
(function ($) {
    'use strict';

    // Ngôn ngữ tiếng Việt mặc định cho mọi bảng DataTables (trước đây lặp lại ở 4 view).
    if ($.fn.dataTable) {
        $.extend(true, $.fn.dataTable.defaults, {
            language: {
                sProcessing: 'Đang xử lý...',
                sLengthMenu: 'Hiển thị _MENU_ mục',
                sZeroRecords: 'Không tìm thấy dòng nào phù hợp',
                sInfo: 'Đang xem _START_ đến _END_ trong tổng số _TOTAL_ mục',
                sInfoEmpty: 'Đang xem 0 đến 0 trong tổng số 0 mục',
                sInfoFiltered: '(được lọc từ _MAX_ mục)',
                sInfoPostFix: '',
                sSearch: 'Tìm kiếm:',
                sUrl: '',
                oPaginate: { sFirst: 'Đầu', sPrevious: 'Trước', sNext: 'Tiếp', sLast: 'Cuối' },
                oAria: {
                    sSortAscending: ': Kích hoạt để sắp xếp cột tăng dần',
                    sSortDescending: ': Kích hoạt để sắp xếp cột giảm dần'
                }
            }
        });
    }

    // Đọc thuộc tính data-* dưới dạng chuỗi (không tự chuyển kiểu như $.fn.data).
    window.layData = function (el, ten) {
        var v = el.getAttribute('data-' + ten);
        return v === null ? '' : v;
    };

    // Nút thao tác POST dùng chung (xóa, khóa, mở khóa…):
    // <button class="btn-xoa" data-form="#formXoa" data-field="id" data-id="..." data-confirm="...">
    // → gán giá trị vào ô ẩn của form POST (có AntiForgeryToken) rồi submit. Không đặt dữ liệu vào onclick để tránh XSS.
    $(document).on('click', '.btn-xoa', function () {
        var form = $(layData(this, 'form') || '#formXoa');
        var thongDiep = layData(this, 'confirm') || 'Xác nhận xóa?';
        if (!form.length || !window.confirm(thongDiep)) return;
        form.find('input[name="' + (layData(this, 'field') || 'id') + '"]').val(layData(this, 'id'));
        form.trigger('submit');
    });

    // Thông báo thành công tự ẩn sau 4 giây; thông báo lỗi giữ lại để người dùng đọc.
    $(function () {
        setTimeout(function () { $('#thongBaoHeThong').fadeOut('slow'); }, 4000);
    });
})(jQuery);
