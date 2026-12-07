const fs = require("fs");
const path = require("path");
const {
    Document,
    Packer,
    Paragraph,
    TextRun,
    HeadingLevel,
    AlignmentType,
    Table,
    TableRow,
    TableCell,
    WidthType,
    BorderStyle,
    ShadingType,
    Header,
    PageNumber,
    PageBreak,
    TableOfContents
} = require("docx");

const PAGE_SIZE_A4 = { width: 11906, height: 16838 };
// Margins: Top 2.5cm (1417), Bottom 2.0cm (1134), Left 3.5cm (1984), Right 2.0cm (1134)
const MARGINS_STANDARD = {
    top: 1417,
    bottom: 1134,
    left: 1984,
    right: 1134,
};

function createP(text, options = {}) {
    let runs;
    if (typeof text === "string") {
        runs = [new TextRun({
            text,
            font: "Times New Roman",
            size: options.size || 28,
            bold: options.bold || false,
            italics: options.italics || false,
            color: options.color || "000000"
        })];
    } else if (Array.isArray(text)) {
        runs = text;
    } else {
        runs = [text];
    }

    return new Paragraph({
        alignment: options.alignment || AlignmentType.JUSTIFIED,
        indent: options.firstLine !== undefined ? { firstLine: options.firstLine } : (options.noIndent ? undefined : { firstLine: 567 }),
        spacing: {
            line: options.line || 360, // 1.5 lines
            before: options.before !== undefined ? options.before : 60,
            after: options.after !== undefined ? options.after : 60,
        },
        children: runs,
    });
}

function createBullet(title, desc) {
    return new Paragraph({
        alignment: AlignmentType.JUSTIFIED,
        indent: { left: 567, hanging: 284 },
        spacing: { line: 360, before: 40, after: 40 },
        children: [
            new TextRun({ text: "• ", font: "Times New Roman", size: 28, bold: true }),
            new TextRun({ text: title + (title.endsWith(":") ? " " : ": "), font: "Times New Roman", size: 28, bold: true }),
            new TextRun({ text: desc, font: "Times New Roman", size: 28 })
        ]
    });
}

function createH1(title) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_1,
        alignment: AlignmentType.CENTER,
        spacing: { before: 200, after: 140, line: 360 },
        children: [
            new TextRun({
                text: title,
                font: "Times New Roman",
                size: 32, // 16pt
                bold: true,
                color: "000000",
            }),
        ],
    });
}

function createH2(title) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_2,
        alignment: AlignmentType.LEFT,
        spacing: { before: 160, after: 60, line: 360 },
        children: [
            new TextRun({
                text: title,
                font: "Times New Roman",
                size: 28, // 14pt
                bold: true,
                color: "000000",
            }),
        ],
    });
}

function createH3(title) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_3,
        alignment: AlignmentType.LEFT,
        spacing: { before: 120, after: 40, line: 360 },
        children: [
            new TextRun({
                text: title,
                font: "Times New Roman",
                size: 28, // 14pt
                bold: true,
                italics: true,
                color: "000000",
            }),
        ],
    });
}

function createTableCaption(numberAndTitle) {
    return new Paragraph({
        alignment: AlignmentType.CENTER,
        spacing: { before: 140, after: 60, line: 360 },
        children: [
            new TextRun({
                text: numberAndTitle,
                font: "Times New Roman",
                size: 28,
                bold: true,
            }),
        ],
    });
}

function createFigureCaption(numberAndTitle, source = "") {
    const runs = [
        new TextRun({
            text: numberAndTitle,
            font: "Times New Roman",
            size: 28,
            bold: true,
        }),
    ];
    if (source) {
        runs.push(new TextRun({
            text: ` (${source})`,
            font: "Times New Roman",
            size: 26,
            italics: true,
        }));
    }
    return new Paragraph({
        alignment: AlignmentType.CENTER,
        spacing: { before: 60, after: 140, line: 360 },
        children: runs,
    });
}

const borderSingle = { style: BorderStyle.SINGLE, size: 4, color: "000000" };
const standardCellBorders = {
    top: borderSingle,
    bottom: borderSingle,
    left: borderSingle,
    right: borderSingle,
};

function createCell(content, options = {}) {
    let pList = [];
    if (typeof content === "string") {
        pList = [new Paragraph({
            alignment: options.align || AlignmentType.LEFT,
            spacing: { line: 280, before: 30, after: 30 },
            children: [
                new TextRun({
                    text: content,
                    font: "Times New Roman",
                    size: options.size || 26,
                    bold: options.bold || false,
                    italics: options.italics || false,
                }),
            ],
        })];
    } else if (Array.isArray(content)) {
        pList = content;
    } else {
        pList = [content];
    }

    return new TableCell({
        children: pList,
        columnSpan: options.colSpan || 1,
        width: options.width ? { size: options.width, type: WidthType.PERCENTAGE } : undefined,
        shading: options.fill ? { type: ShadingType.CLEAR, fill: options.fill } : undefined,
        borders: options.borders || standardCellBorders,
        margins: { top: 60, bottom: 60, left: 100, right: 100 },
    });
}

function buildUseCaseTable(ucCode, ucName, actor, desc, trigger, preCond, postCond, mainFlow, altFlow) {
    const rows = [];

    rows.push(new TableRow({
        children: [
            createCell("Mã Use Case", { width: 22, bold: true, fill: "EAEAEA" }),
            createCell(ucCode, { width: 28, bold: true }),
            createCell("Tên Use Case", { width: 22, bold: true, fill: "EAEAEA" }),
            createCell(ucName, { width: 28, bold: true }),
        ]
    }));

    rows.push(new TableRow({
        children: [
            createCell("Tác nhân", { bold: true, fill: "F5F5F5" }),
            createCell(actor, { colSpan: 3 }),
        ]
    }));

    rows.push(new TableRow({
        children: [
            createCell("Mô tả", { bold: true, fill: "F5F5F5" }),
            createCell(desc, { colSpan: 3 }),
        ]
    }));

    rows.push(new TableRow({
        children: [
            createCell("Sự kiện kích hoạt", { bold: true, fill: "F5F5F5" }),
            createCell(trigger, { colSpan: 3 }),
        ]
    }));

    rows.push(new TableRow({
        children: [
            createCell("Tiền điều kiện", { bold: true, fill: "F5F5F5" }),
            createCell(preCond, { colSpan: 3 }),
        ]
    }));

    rows.push(new TableRow({
        children: [
            createCell("Luồng sự kiện chính", { colSpan: 4, bold: true, fill: "E0E0E0", align: AlignmentType.CENTER }),
        ]
    }));
    rows.push(new TableRow({
        children: [
            createCell("Bước (#)", { width: 12, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
            createCell("Thực hiện bởi", { width: 28, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
            createCell("Hành động chi tiết", { colSpan: 2, width: 60, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
        ]
    }));

    mainFlow.forEach(step => {
        rows.push(new TableRow({
            children: [
                createCell(step.step, { align: AlignmentType.CENTER }),
                createCell(step.actor, { bold: step.actor === "Hệ thống" }),
                createCell(step.action, { colSpan: 2 }),
            ]
        }));
    });

    rows.push(new TableRow({
        children: [
            createCell("Luồng sự kiện thay thế (Ngoại lệ)", { colSpan: 4, bold: true, fill: "E0E0E0", align: AlignmentType.CENTER }),
        ]
    }));
    rows.push(new TableRow({
        children: [
            createCell("Bước (#)", { width: 12, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
            createCell("Thực hiện bởi", { width: 28, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
            createCell("Hành động xử lý ngoại lệ", { colSpan: 2, width: 60, bold: true, align: AlignmentType.CENTER, fill: "F0F0F0" }),
        ]
    }));

    altFlow.forEach(step => {
        rows.push(new TableRow({
            children: [
                createCell(step.step, { align: AlignmentType.CENTER }),
                createCell(step.actor, { bold: step.actor === "Hệ thống" }),
                createCell(step.action, { colSpan: 2 }),
            ]
        }));
    });

    rows.push(new TableRow({
        children: [
            createCell("Hậu điều kiện", { bold: true, fill: "F5F5F5" }),
            createCell(postCond, { colSpan: 3 }),
        ]
    }));

    return new Table({
        width: { size: 100, type: WidthType.PERCENTAGE },
        rows: rows,
    });
}

// ==================== SECTION 1: FRONT MATTER (Trang đầu) ====================
// Fit perfectly on Page 1 (Cover) without spilling over
const frontMatterChildren = [
    // Trang bìa chuẩn HaUI (Được canh chỉnh khoảng cách vừa khít 1 trang A4)
    createP("BỘ CÔNG THƯƠNG", { alignment: AlignmentType.CENTER, bold: true, size: 26, before: 60, after: 20, noIndent: true }),
    createP("TRƯỜNG ĐẠI HỌC CÔNG NGHIỆP HÀ NỘI", { alignment: AlignmentType.CENTER, bold: true, size: 28, before: 0, after: 20, noIndent: true }),
    createP("KHOA CÔNG NGHỆ THÔNG TIN", { alignment: AlignmentType.CENTER, bold: true, size: 26, before: 0, after: 120, noIndent: true }),
    
    createP("----------------------------------------", { alignment: AlignmentType.CENTER, size: 22, before: 0, after: 200, noIndent: true }),

    createP("ĐỒ ÁN TỐT NGHIỆP ĐẠI HỌC", { alignment: AlignmentType.CENTER, bold: true, size: 34, before: 100, after: 40, noIndent: true }),
    createP("NGÀNH: CÔNG NGHỆ THÔNG TIN", { alignment: AlignmentType.CENTER, bold: true, size: 26, before: 0, after: 240, noIndent: true }),

    createP("ĐỀ TÀI:", { alignment: AlignmentType.CENTER, bold: true, size: 26, before: 60, after: 40, noIndent: true }),
    createP("XÂY DỰNG ỨNG DỤNG WEB QUẢN LÝ SINH VIÊN", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 0, after: 40, noIndent: true }),
    createP("TRƯỜNG ĐẠI HỌC SOVIA", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 0, after: 360, noIndent: true }),

    new Table({
        width: { size: 85, type: WidthType.PERCENTAGE },
        alignment: AlignmentType.CENTER,
        borders: {
            top: { style: BorderStyle.NONE },
            bottom: { style: BorderStyle.NONE },
            left: { style: BorderStyle.NONE },
            right: { style: BorderStyle.NONE },
            insideHorizontal: { style: BorderStyle.NONE },
            insideVertical: { style: BorderStyle.NONE }
        },
        rows: [
            new TableRow({
                children: [
                    createCell("Giảng viên hướng dẫn:", { width: 45, bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                    createCell("ThS. Vũ Thị Dương", { width: 55, bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                ]
            }),
            new TableRow({
                children: [
                    createCell("Sinh viên thực hiện:", { bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                    createCell("Phan Văn Hòa", { bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                ]
            }),
            new TableRow({
                children: [
                    createCell("Mã sinh viên:", { bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                    createCell("2022603088", { borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                ]
            }),
            new TableRow({
                children: [
                    createCell("Lớp:", { bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                    createCell("2022DHCNTT03", { borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                ]
            }),
            new TableRow({
                children: [
                    createCell("Khóa:", { bold: true, borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                    createCell("17 (2022 - 2026)", { borders: { top: { style: BorderStyle.NONE }, bottom: { style: BorderStyle.NONE }, left: { style: BorderStyle.NONE }, right: { style: BorderStyle.NONE } } }),
                ]
            }),
        ]
    }),

    createP("Hà Nội, Năm 2026", { alignment: AlignmentType.CENTER, bold: true, size: 28, before: 360, after: 60, noIndent: true }),
    new Paragraph({ children: [new PageBreak()] }),

    // Trang 2: Lời cam đoan
    createP("LỜI CAM ĐOAN", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 60, after: 180, noIndent: true }),
    createP("Tôi xin cam đoan bản đồ án tốt nghiệp với đề tài “Xây dựng ứng dụng web quản lý sinh viên Trường Đại học Sovia” là công trình nghiên cứu và thực hiện độc lập của bản thân tôi, dưới sự hướng dẫn trực tiếp của ThS. Vũ Thị Dương."),
    createP("Các số liệu, kết quả khảo sát hiện trạng và các thông tin phân tích thiết kế, cài đặt thử nghiệm nêu trong đồ án là hoàn toàn trung thực, khách quan và chưa từng được công bố trong bất kỳ công trình nghiên cứu nào khác. Mọi tài liệu tham khảo, trích dẫn đều đã được ghi rõ nguồn gốc xuất xứ theo đúng quy định học thuật."),
    createP("Nếu có bất kỳ sự sao chép hay gian lận học thuật nào, tôi xin chịu hoàn toàn trách nhiệm trước Hội đồng chấm đồ án tốt nghiệp và Nhà trường."),
    createP("Hà Nội, ngày ... tháng ... năm 2026", { alignment: AlignmentType.RIGHT, italics: true, size: 28, before: 180, after: 40, noIndent: true }),
    createP("Sinh viên thực hiện", { alignment: AlignmentType.RIGHT, bold: true, size: 28, before: 0, after: 300, noIndent: true }),
    createP("Phan Văn Hòa", { alignment: AlignmentType.RIGHT, bold: true, size: 28, before: 200, after: 60, noIndent: true }),
    new Paragraph({ children: [new PageBreak()] }),

    // Trang 3: Lời cảm ơn
    createP("LỜI CẢM ƠN", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 60, after: 180, noIndent: true }),
    createP("Trong suốt quá trình học tập tại Khoa Công nghệ Thông tin - Trường Đại học Công nghiệp Hà Nội và thực hiện đề tài tốt nghiệp, tôi đã nhận được sự quan tâm, giúp đỡ nhiệt tình từ các Thầy Cô giáo, gia đình và bạn bè."),
    createP("Trước hết, tôi xin bày tỏ lòng biết ơn sâu sắc nhất tới cô ThS. Vũ Thị Dương, người đã luôn tận tình hướng dẫn, định hướng khoa học và động viên, hỗ trợ tôi hoàn thành đồ án này."),
    createP("Tôi cũng xin chân thành cảm ơn Ban Giám hiệu, các cán bộ tại Phòng Đào tạo và Phòng Công tác Học sinh - Sinh viên của Trường Đại học Sovia đã tạo điều kiện thuận lợi, cung cấp thông tin khảo sát thực tế quý báu để tôi xây dựng hệ thống quản lý sát với nhu cầu thực tiễn."),
    createP("Do thời gian và kiến thức còn hạn chế, đồ án chắc chắn không tránh khỏi những thiếu sót. Tôi rất mong nhận được những ý kiến đóng góp quý báu từ Quý Thầy Cô trong Hội đồng để sản phẩm ngày càng được hoàn thiện hơn."),
    createP("Xin trân trọng cảm ơn!", { italics: true, size: 28, before: 100, after: 60 }),
    new Paragraph({ children: [new PageBreak()] }),

    // Trang 4: Mục lục
    createP("MỤC LỤC", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 60, after: 180, noIndent: true }),
    new TableOfContents("Mục lục", {
        hyperlink: true,
        headingStyleRange: "1-4",
    }),
    new Paragraph({ children: [new PageBreak()] }),

    // Trang 5: Danh mục từ viết tắt
    createP("DANH MỤC CÁC TỪ VIẾT TẮT", { alignment: AlignmentType.CENTER, bold: true, size: 32, before: 60, after: 180, noIndent: true }),
    new Table({
        width: { size: 100, type: WidthType.PERCENTAGE },
        rows: [
            new TableRow({
                children: [
                    createCell("STT", { width: 12, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Từ viết tắt", { width: 28, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Thuật ngữ đầy đủ (Tiếng Việt / Tiếng Anh)", { width: 60, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                ]
            }),
            new TableRow({ children: [createCell("1", { align: AlignmentType.CENTER }), createCell("CNTT", { bold: true }), createCell("Công nghệ thông tin")] }),
            new TableRow({ children: [createCell("2", { align: AlignmentType.CENTER }), createCell("CSDL", { bold: true }), createCell("Cơ sở dữ liệu")] }),
            new TableRow({ children: [createCell("3", { align: AlignmentType.CENTER }), createCell("CTHSSV", { bold: true }), createCell("Công tác Học sinh - Sinh viên")] }),
            new TableRow({ children: [createCell("4", { align: AlignmentType.CENTER }), createCell("ĐA, KLTN", { bold: true }), createCell("Đồ án, Khóa luận tốt nghiệp")] }),
            new TableRow({ children: [createCell("5", { align: AlignmentType.CENTER }), createCell("GVHD", { bold: true }), createCell("Giảng viên hướng dẫn")] }),
            new TableRow({ children: [createCell("6", { align: AlignmentType.CENTER }), createCell("HaUI", { bold: true }), createCell("Trường Đại học Công nghiệp Hà Nội")] }),
            new TableRow({ children: [createCell("7", { align: AlignmentType.CENTER }), createCell("HTML/CSS", { bold: true }), createCell("HyperText Markup Language / Cascading Style Sheets")] }),
            new TableRow({ children: [createCell("8", { align: AlignmentType.CENTER }), createCell("Sovia", { bold: true }), createCell("Trường Đại học Sovia")] }),
            new TableRow({ children: [createCell("9", { align: AlignmentType.CENTER }), createCell("SVTH", { bold: true }), createCell("Sinh viên thực hiện")] }),
            new TableRow({ children: [createCell("10", { align: AlignmentType.CENTER }), createCell("UC", { bold: true }), createCell("Use Case (Ca sử dụng)")] }),
            new TableRow({ children: [createCell("11", { align: AlignmentType.CENTER }), createCell("UI/UX", { bold: true }), createCell("Giao diện người dùng / Trải nghiệm người dùng")] }),
        ]
    }),
    new Paragraph({ children: [new PageBreak()] }),

    // Trang 6: Danh mục bảng biểu & hình vẽ
    createP("DANH MỤC CÁC BẢNG BIỂU", { alignment: AlignmentType.CENTER, bold: true, size: 30, before: 60, after: 120, noIndent: true }),
    createBullet("Bảng 2.1", "Đặc tả ca sử dụng Đăng nhập (UC01)"),
    createBullet("Bảng 2.2", "Đặc tả ca sử dụng Quản lý sinh viên (UC02)"),
    createBullet("Bảng 2.3", "Đặc tả ca sử dụng Quản lý giảng viên (UC03)"),
    createBullet("Bảng 3.1", "Cấu trúc dữ liệu bảng Sinh viên (tbl_SinhVien)"),
    createBullet("Bảng 3.2", "Cấu trúc dữ liệu bảng Lớp học phần (tbl_LopHocPhan)"),
    createBullet("Bảng 3.3", "Cấu trúc dữ liệu bảng Điểm học phần (tbl_Diem)"),

    createP("DANH MỤC CÁC HÌNH VẼ", { alignment: AlignmentType.CENTER, bold: true, size: 30, before: 180, after: 120, noIndent: true }),
    createBullet("Hình 2.1", "Sơ đồ ca sử dụng (Use Case Diagram) tổng quan hệ thống"),
    createBullet("Hình 3.1", "Sơ đồ thực thể liên kết (ERD) của cơ sở dữ liệu"),
    createBullet("Hình 3.2", "Kiến trúc phân tầng của ứng dụng web"),
    createBullet("Hình 4.1", "Giao diện Bảng điều khiển (Dashboard) quản lý sinh viên"),
    createBullet("Hình 4.2", "Giao diện Quản lý danh sách sinh viên và bộ lọc tìm kiếm"),
    createBullet("Hình 4.3", "Giao diện Nhập và cập nhật bảng điểm học phần"),
];

// Use Case Data
const uc01Main = [
    { step: "1", actor: "Hệ thống", action: "Hệ thống kiểm tra trạng thái phiên làm việc. Nếu chưa đăng nhập, điều hướng người dùng về trang Đăng nhập." },
    { step: "2", actor: "Hệ thống", action: "Hiển thị biểu mẫu đăng nhập (Tên đăng nhập, Mật khẩu)." },
    { step: "3", actor: "Admin / Giảng viên", action: "Nhập tên đăng nhập, mật khẩu và nhấn nút 'Đăng nhập'." },
    { step: "4", actor: "Hệ thống", action: "Kiểm tra tính hợp lệ của thông tin xác thực, khởi tạo phiên làm việc và điều hướng vào trang Tổng quan (Dashboard)." },
];
const uc01Alt = [
    { step: "4a", actor: "Hệ thống", action: "Nếu sai tên đăng nhập hoặc mật khẩu, hệ thống hiển thị thông báo lỗi 'Tài khoản hoặc mật khẩu không chính xác' và yêu cầu người dùng nhập lại." },
];

const uc02Main = [
    { step: "1", actor: "Admin", action: "Chọn menu 'Quản lý sinh viên' trên thanh điều hướng." },
    { step: "2", actor: "Hệ thống", action: "Hiển thị danh sách sinh viên hiện có, tích hợp bộ lọc tìm kiếm và các nút thao tác." },
    { step: "3", actor: "Admin", action: "Chọn một trong các chức năng: Thêm mới, Chỉnh sửa, hoặc Xóa sinh viên." },
    { step: "4", actor: "Admin", action: "Luồng Thêm mới: Nhấn nút 'Thêm sinh viên'." },
    { step: "5", actor: "Hệ thống", action: "Hiển thị biểu mẫu nhập thông tin chi tiết của sinh viên." },
    { step: "6", actor: "Admin", action: "Nhập đầy đủ thông tin sinh viên (Mã SV, Họ tên, Ngày sinh, Lớp, Ngành...) và nhấn 'Xác nhận'." },
    { step: "7", actor: "Hệ thống", action: "Kiểm tra dữ liệu hợp lệ, lưu sinh viên vào cơ sở dữ liệu và thông báo 'Thêm mới sinh viên thành công'." },
    { step: "8", actor: "Admin", action: "Luồng Chỉnh sửa: Nhấn nút 'Sửa' tại dòng sinh viên tương ứng." },
    { step: "9", actor: "Hệ thống", action: "Hiển thị biểu mẫu chứa sẵn thông tin hiện tại của sinh viên cần chỉnh sửa." },
    { step: "10", actor: "Admin", action: "Chỉnh sửa các trường thông tin cần cập nhật và nhấn nút 'Xác nhận'." },
    { step: "11", actor: "Hệ thống", action: "Kiểm tra dữ liệu hợp lệ, cập nhật vào cơ sở dữ liệu và thông báo 'Cập nhật thành công'." },
    { step: "12", actor: "Admin", action: "Luồng Xóa: Chọn sinh viên cần xóa và nhấn nút 'Xóa'." },
    { step: "13", actor: "Hệ thống", action: "Hiển thị hộp thoại xác nhận xóa. Khi Admin xác nhận, hệ thống xóa hồ sơ sinh viên và thông báo 'Xóa sinh viên thành công'." },
];
const uc02Alt = [
    { step: "7a, 11a", actor: "Hệ thống", action: "Nếu thông tin nhập vào bị trống, sai định dạng hoặc trùng mã sinh viên, hệ thống hiển thị cảnh báo lỗi cụ thể và giữ nguyên dữ liệu trên biểu mẫu." },
    { step: "13a", actor: "Hệ thống", action: "Nếu sinh viên đã có dữ liệu ràng buộc (đang được gán trong lớp học phần hoặc đã có điểm thi), hệ thống từ chối xóa và hiển thị thông báo ràng buộc toàn vẹn dữ liệu." },
];

const uc03Main = [
    { step: "1", actor: "Admin", action: "Chọn menu 'Quản lý giảng viên'." },
    { step: "2", actor: "Hệ thống", action: "Hiển thị danh sách giảng viên kèm tài khoản tương ứng." },
    { step: "3", actor: "Admin", action: "Lựa chọn thao tác: Thêm mới, Sửa thông tin, hoặc Xóa giảng viên." },
    { step: "4", actor: "Admin", action: "Luồng Thêm: Nhấn nút 'Thêm giảng viên'." },
    { step: "5", actor: "Hệ thống", action: "Hiển thị biểu mẫu nhập thông tin giảng viên và tài khoản cấp phát." },
    { step: "6", actor: "Admin", action: "Nhập thông tin giảng viên và nhấn nút 'Xác nhận'." },
    { step: "7", actor: "Hệ thống", action: "Kiểm tra thông tin hợp lệ, lưu giảng viên và khởi tạo tài khoản đăng nhập tương ứng, thông báo 'Thêm thành công'." },
    { step: "8", actor: "Admin", action: "Luồng Sửa: Chọn nút 'Sửa' tương ứng với giảng viên cần cập nhật." },
    { step: "9", actor: "Hệ thống", action: "Hiển thị biểu mẫu cập nhật thông tin." },
    { step: "10", actor: "Admin", action: "Cập nhật thông tin giảng viên (hoặc cấp lại mật khẩu) và nhấn 'Xác nhận'." },
    { step: "11", actor: "Hệ thống", action: "Kiểm tra hợp lệ, lưu cập nhật vào cơ sở dữ liệu và thông báo thành công." },
    { step: "12", actor: "Admin", action: "Luồng Xóa: Chọn giảng viên cần xóa và nhấn nút 'Xóa'." },
    { step: "13", actor: "Hệ thống", action: "Hiển thị thông báo xác nhận xóa. Khi xác nhận, hệ thống xóa giảng viên cùng tài khoản tương ứng và thông báo 'Xóa thành công'." },
];
const uc03Alt = [
    { step: "7a, 11a", actor: "Hệ thống", action: "Nếu thông tin không hợp lệ hoặc tên tài khoản đã tồn tại, hệ thống hiển thị thông báo lỗi và yêu cầu điều chỉnh." },
    { step: "13a", actor: "Hệ thống", action: "Nếu giảng viên đang phụ trách giảng dạy lớp học phần trong kỳ học hiện tại, hệ thống từ chối xóa và thông báo ràng buộc lịch trình giảng dạy." },
];

const bodyMatterChildren = [
    // ==================== CHƯƠNG 1 ====================
    createH1("CHƯƠNG 1: KHẢO SÁT HIỆN TRẠNG VÀ BÀI TOÁN QUẢN LÝ"),
    
    createH2("1.1. GIỚI THIỆU CƠ QUAN / ĐƠN VỊ KHẢO SÁT: TRƯỜNG ĐẠI HỌC SOVIA"),
    
    createH3("1.1.1. Thông tin chung về đơn vị"),
    createBullet("Tên cơ quan, đơn vị khảo sát", "Trường Đại học Sovia (Sovia University)."),
    createBullet("Địa chỉ trụ sở chính", "Số 431 đường Tam Trinh, phường Hoàng Văn Thụ, quận Hoàng Mai, thành phố Hà Nội."),
    createBullet("Lĩnh vực hoạt động", "Đào tạo đa ngành trình độ đại học định hướng ứng dụng thực tiễn, tập trung vào các khối ngành Công nghệ thông tin, Kinh tế, Quản trị kinh doanh và Ngôn ngữ."),
    createBullet("Quy mô đào tạo", "Khoảng 3.000 - 5.000 sinh viên chính quy, với cơ cấu tổ chức gọn nhẹ, rất phù hợp cho việc tối ưu hóa các quy trình quản lý đào tạo và công tác sinh viên."),
    createP("Các bộ phận và đơn vị trực thuộc liên quan trực tiếp đến công tác quản lý học sinh - sinh viên tại trường bao gồm:"),
    createBullet("Phòng Công tác Học sinh - Sinh viên (CTHSSV)", "Là đơn vị đầu mối chịu trách nhiệm quản lý toàn diện về mặt hành chính đối với sinh viên toàn trường."),
    createBullet("Hệ thống các Khoa chuyên môn", "Là nơi trực tiếp quản lý chuyên ngành đào tạo và theo dõi tiến độ học tập hằng ngày của sinh viên."),
    createBullet("Đội ngũ Cán bộ quản lý Khoa và Ban Cán sự lớp", "Phối hợp trực tiếp với Phòng CTHSSV và Phòng Đào tạo trong việc đôn đốc sinh viên, nắm bắt tình hình học tập, sĩ số cũng như giải đáp các vướng mắc phát sinh trong quá trình học tập tại trường."),

    createH3("1.1.2. Cơ cấu tổ chức liên quan đến bài toán quản lý giáo vụ"),
    createP("Tại Trường Đại học Sovia, công tác quản lý đào tạo, quản lý lớp học phần, điểm số và hồ sơ sinh viên được phối hợp nhịp nhàng giữa ba lực lượng nòng cốt: Phòng Đào tạo (quản lý chung), các Khoa chuyên môn và đội ngũ Giảng viên giảng dạy trực tiếp."),

    createH3("1.1.3. Chức năng, nhiệm vụ của các bộ phận liên quan"),
    createP("Mỗi bộ phận trong trường đảm nhận các vai trò và phạm vi trách nhiệm cụ thể như sau:"),
    createP("a) Phòng Đào tạo Trường Đại học Sovia (Đơn vị đóng vai trò Quản trị viên - Admin):", { bold: true }),
    createBullet("Quản lý cơ sở dữ liệu hồ sơ sinh viên", "Lưu trữ thông tin từ khi nhập học, phân chia lớp chuyên ngành, theo dõi quá trình học tập và xét trạng thái (Đang học, Bảo lưu, Tốt nghiệp)."),
    createBullet("Quản lý danh mục môn học", "Xây dựng danh mục môn học, cấu hình số tín chỉ và tỷ lệ điểm thành phần theo quy chế đào tạo của trường."),
    createBullet("Tổ chức đào tạo theo kỳ", "Lập kế hoạch mở các lớp học phần theo học kỳ, phân bổ lịch học và phân công giảng viên phụ trách."),
    createBullet("Kiểm soát sĩ số và hệ thống", "Kiểm soát số lượng sinh viên trong từng lớp và ngăn chặn các xung đột lịch trình."),

    createP("b) Phòng Công tác Học sinh - Sinh viên (CTHSSV):", { bold: true }),
    createBullet("Quản lý hồ sơ hành chính", "Quản lý toàn bộ hồ sơ hành chính của sinh viên từ khi nhập học đến khi tốt nghiệp (thông tin cá nhân, ngành học, diện chính sách, khen thưởng, kỷ luật)."),
    createBullet("Theo dõi biến động học tập", "Cập nhật trạng thái sinh viên (đang học, bảo lưu, thôi học, tạm đình chỉ, chuẩn bị xét tốt nghiệp)."),
    createBullet("Xử lý thủ tục hành chính", "Tiếp nhận và giải quyết các đơn từ hành chính của sinh viên (giấy xác nhận sinh viên, xin bảo lưu, chuyển lớp, phúc khảo...)."),

    createP("c) Các Khoa chuyên môn và Ban Cán sự lớp chuyên ngành:", { bold: true }),
    createBullet("Khoa Công nghệ Thông tin (CNTT)", "Quản lý các lớp chuyên ngành CNTT, Kỹ thuật phần mềm, Hệ thống thông tin (ví dụ: các lớp 2022DHCNTT...)."),
    createBullet("Khoa Kinh tế & Quản trị Kinh doanh", "Quản lý các lớp chuyên ngành Quản trị kinh doanh, Tài chính - Ngân hàng, Kế toán."),
    createBullet("Khoa Ngôn ngữ và Khoa học Cơ bản", "Quản lý các lớp chuyên ngành Tiếng Anh thương mại và các học phần đại cương chung toàn trường."),
    createBullet("Vai trò của Ban Cán sự lớp", "Đại diện cho sinh viên trong lớp chuyên ngành, phối hợp với Khoa và Phòng CTHSSV trong việc đôn đốc sinh viên cập nhật thông tin, theo dõi lịch sinh hoạt và nắm bắt tình hình biến động sĩ số của lớp."),

    createH2("1.2. MÔ TẢ HỆ THỐNG VÀ CÁC PHƯƠNG PHÁP KHẢO SÁT THU THẬP THÔNG TIN"),
    
    createH3("1.2.1. Mục đích và nhiệm vụ của hệ thống cần xây dựng"),
    createP("Hệ thống Quản lý sinh viên được xây dựng nhằm phục vụ cấp Phòng Công tác Học sinh - Sinh viên và các Khoa chuyên môn tại Trường Đại học Sovia, giải quyết các nhiệm vụ trọng tâm sau:"),
    createBullet("Quản lý tập trung hồ sơ sinh viên", "Số hóa và lưu trữ toàn bộ cơ sở dữ liệu về sinh viên toàn trường từ khi nhập học, phân chia theo lớp chuyên ngành, theo dõi quá trình học tập cho đến khi tốt nghiệp."),
    createBullet("Quản lý biến động học tập và trạng thái", "Theo dõi, cập nhật và xử lý chính xác trạng thái học tập của sinh viên (đang học, bảo lưu, thôi học, tạm đình chỉ hoặc tốt nghiệp) nhằm phục vụ công tác hành chính nhanh chóng, minh bạch."),
    createBullet("Quản lý liên kết lớp học phần và điểm số cơ bản", "Quản lý danh mục môn học, phân bổ danh sách sinh viên vào các lớp học phần tương ứng, hỗ trợ ghi nhận và theo dõi kết quả đánh giá học tập của sinh viên theo đúng quy chế đào tạo."),
    createBullet("Cung cấp các công cụ hỗ trợ tiện ích", "Hỗ trợ tìm kiếm, lọc dữ liệu nhanh chóng; tích hợp tính năng Import/Export dữ liệu qua file Excel giúp cán bộ quản lý nhập liệu số lượng lớn; cung cấp Bảng điều khiển (Dashboard) trực quan hiển thị tổng quan số lượng sinh viên và thống kê tình trạng học tập."),

    createH3("1.2.2. Phương pháp khảo sát và thu thập thông tin nghiệp vụ"),
    createP("Để nắm bắt chính xác các quy trình nghiệp vụ và yêu cầu chức năng của hệ thống tại Trường Đại học Sovia, tác giả đã áp dụng phối hợp các phương pháp khảo sát thực tế sau:"),
    createBullet("Phương pháp phỏng vấn chuyên sâu", "Trực tiếp phỏng vấn cán bộ phụ trách tại Phòng Đào tạo và Phòng CTHSSV về quy trình tiếp nhận hồ sơ, quản lý biến động trạng thái sinh viên và cách thức tổng hợp điểm thi."),
    createBullet("Phương pháp nghiên cứu tài liệu và biểu mẫu", "Thu thập, phân tích các mẫu đơn từ hành chính, biểu mẫu danh sách lớp, sổ điểm học phần và các quy định đào tạo theo học chế tín chỉ hiện hành của trường."),
    createBullet("Phương pháp quan sát thực địa", "Quan sát thực tế các thao tác xử lý dữ liệu hàng ngày của cán bộ giáo vụ để phát hiện các khâu thủ công gây mất nhiều thời gian, từ đó đề xuất giải pháp tự động hóa bằng phần mềm."),
    new Paragraph({ children: [new PageBreak()] }),

    // ==================== CHƯƠNG 2 ====================
    createH1("CHƯƠNG 2: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG"),

    createH2("2.1. CÁC TÁC NHÂN HỆ THỐNG"),
    createP("Hệ thống xác định các tác nhân chính tham gia vào quá trình vận hành và khai thác dữ liệu, bao gồm:"),

    createH3("2.1.1. Cán bộ quản lý / Giảng viên (Đóng vai trò người sử dụng nghiệp vụ)"),
    createP("Trong hệ thống quản lý sinh viên tại Trường Đại học Sovia, cán bộ phòng CTHSSV hoặc giảng viên/cán bộ khoa là những người trực tiếp làm việc với hồ sơ, theo dõi quá trình học tập và đánh giá kết quả của sinh viên."),
    createBullet("Vai trò chính", "Theo dõi danh sách sinh viên theo lớp chuyên ngành, cập nhật thông tin cá nhân, theo dõi chuyên cần, đánh giá điểm số học tập và quản lý các lớp học phần được phân công."),
    createBullet("Các chức năng chính", "Xem danh sách các lớp học phần được phân công; Xem danh sách sinh viên trong từng lớp; Nhập và cập nhật điểm sinh viên."),
    createP("Nhằm đảm bảo tính toàn vẹn của dữ liệu, giảng viên chỉ có quyền thao tác trên các lớp học phần được phân công và không được phép thay đổi các thông tin quản trị như danh mục sinh viên, môn học hay mở lớp học phần mới."),

    createH3("2.1.2. Quản trị viên (Admin)"),
    createP("Đội ngũ quản trị viên, đại diện cho chuyên viên phòng Công tác Học sinh - Sinh viên hoặc bộ phận CNTT của nhà trường, là người trực tiếp chịu trách nhiệm vận hành toàn bộ hệ thống thông tin."),
    createBullet("Vai trò chính", "Kiểm soát toàn bộ cơ sở dữ liệu gốc, quản lý phân quyền tài khoản, cấu hình danh mục môn học, lớp học phần và đảm bảo tính toàn vẹn, bảo mật cho toàn bộ hệ thống."),
    createBullet("Các chức năng cốt lõi", "Đăng nhập hệ thống; Quản lý sinh viên (thêm, sửa, xóa, tìm kiếm); Quản lý môn học; Quản lý lớp học phần; Quản lý sinh viên trong lớp học phần; Quản lý điểm số; Import/Export dữ liệu qua file Excel."),

    createH2("2.2. ĐẶC TẢ CHI TIẾT CÁC CA SỬ DỤNG (USE CASE)"),
    createP("Hệ thống được mô hình hóa thành các ca sử dụng chính nhằm làm rõ quy trình tương tác giữa người dùng và phần mềm. Dưới đây là đặc tả chi tiết của từng ca sử dụng tiêu biểu."),

    createH3("2.2.1. Đặc tả ca sử dụng “Đăng nhập” (UC01)"),
    createP("Ca sử dụng Đăng nhập cho phép Quản trị viên và Giảng viên xác thực danh tính để truy cập vào các chức năng tương ứng của hệ thống. Thông tin chi tiết được trình bày trong Bảng 2.1."),
    createTableCaption("Bảng 2.1: Đặc tả ca sử dụng Đăng nhập"),
    buildUseCaseTable(
        "UC01",
        "Đăng nhập hệ thống",
        "Admin, Giảng viên",
        "Cho phép người dùng đăng nhập tài khoản vào hệ thống để bắt đầu phiên làm việc.",
        "Người dùng truy cập vào trang web của hệ thống.",
        "Người dùng đã được cấp tài khoản hợp lệ và chưa đăng nhập vào hệ thống.",
        "Phiên làm việc được khởi tạo, người dùng được điều hướng đến trang Tổng quan (Dashboard).",
        uc01Main,
        uc01Alt
    ),
    createP(""),

    createH3("2.2.2. Đặc tả ca sử dụng “Quản lý sinh viên” (UC02)"),
    createP("Ca sử dụng Quản lý sinh viên cho phép Quản trị viên thêm mới, sửa đổi thông tin hoặc xóa sinh viên khỏi cơ sở dữ liệu. Toàn bộ quy trình và các kịch bản ngoại lệ được mô tả chi tiết tại Bảng 2.2."),
    createTableCaption("Bảng 2.2: Đặc tả ca sử dụng Quản lý sinh viên"),
    buildUseCaseTable(
        "UC02",
        "Quản lý sinh viên",
        "Quản trị viên (Admin)",
        "Cho phép quản trị viên thêm mới, cập nhật, tra cứu và xóa thông tin sinh viên lưu trữ trong CSDL.",
        "Quản trị viên chọn chức năng 'Quản lý sinh viên' từ menu chính.",
        "Quản trị viên đã đăng nhập thành công vào hệ thống với quyền hạn hợp lệ.",
        "Dữ liệu sinh viên trong cơ sở dữ liệu được cập nhật mới nhất và đồng bộ trên giao diện.",
        uc02Main,
        uc02Alt
    ),
    createP(""),

    createH3("2.2.3. Đặc tả ca sử dụng “Quản lý giảng viên” (UC03)"),
    createP("Ca sử dụng Quản lý giảng viên hỗ trợ việc quản lý thông tin nhân sự giảng dạy và tự động cấp phát/khóa tài khoản tương ứng, được thể hiện cụ thể trong Bảng 2.3."),
    createTableCaption("Bảng 2.3: Đặc tả ca sử dụng Quản lý giảng viên"),
    buildUseCaseTable(
        "UC03",
        "Quản lý giảng viên",
        "Quản trị viên (Admin)",
        "Cho phép quản trị viên thêm mới, chỉnh sửa thông tin hoặc xóa giảng viên cùng tài khoản đăng nhập tương ứng.",
        "Quản trị viên chọn chức năng 'Quản lý giảng viên'.",
        "Quản trị viên đã đăng nhập vào hệ thống.",
        "Hồ sơ giảng viên và tài khoản người dùng được lưu trữ hoặc cập nhật tương ứng trong CSDL.",
        uc03Main,
        uc03Alt
    ),
    new Paragraph({ children: [new PageBreak()] }),

    // ==================== CHƯƠNG 3 ====================
    createH1("CHƯƠNG 3: THIẾT KẾ CƠ SỞ DỮ LIỆU VÀ KIẾN TRÚC HỆ THỐNG"),

    createH2("3.1. THIẾT KẾ CƠ SỞ DỮ LIỆU"),
    createP("Cơ sở dữ liệu của hệ thống được thiết kế theo chuẩn quan hệ (Relational Database) nhằm đảm bảo tính toàn vẹn dữ liệu, tối ưu hóa tốc độ truy vấn và hạn chế tối đa dư thừa thông tin."),

    createH3("3.1.1. Sơ đồ thực thể liên kết (ERD)"),
    createP("Sơ đồ thực thể liên kết biểu diễn mối quan hệ giữa các thực thể cốt lõi bao gồm: Sinh viên, Lớp chuyên ngành, Môn học, Lớp học phần, Giảng viên và Bảng điểm, được thể hiện chi tiết tại Hình 3.1."),
    
    // Khung placeholder cho hình vẽ
    createP("[CHÈN ẢNH SƠ ĐỒ THỰC THỂ LIÊN KẾT ERD TẠI ĐÂY]", { alignment: AlignmentType.CENTER, italics: true, size: 26, before: 150, after: 60, noIndent: true }),
    createFigureCaption("Hình 3.1: Sơ đồ thực thể liên kết (ERD) của hệ thống Quản lý sinh viên"),

    createH3("3.1.2. Thiết kế chi tiết các bảng dữ liệu"),
    createP("Cấu trúc chi tiết của các bảng dữ liệu chính trong hệ thống được thiết kế như sau:"),
    createP("a) Bảng Sinh viên (tbl_SinhVien):", { bold: true }),
    createP("Bảng lưu trữ hồ sơ cá nhân và trạng thái học tập của sinh viên, được trình bày trong Bảng 3.1."),
    createTableCaption("Bảng 3.1: Cấu trúc dữ liệu bảng Sinh viên (tbl_SinhVien)"),
    new Table({
        width: { size: 100, type: WidthType.PERCENTAGE },
        rows: [
            new TableRow({
                children: [
                    createCell("STT", { width: 10, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Tên trường", { width: 25, bold: true, fill: "EAEAEA" }),
                    createCell("Kiểu dữ liệu", { width: 20, bold: true, fill: "EAEAEA" }),
                    createCell("Khóa", { width: 15, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Mô tả ý nghĩa", { width: 30, bold: true, fill: "EAEAEA" }),
                ]
            }),
            new TableRow({ children: [createCell("1", { align: AlignmentType.CENTER }), createCell("MaSV", { bold: true }), createCell("VARCHAR(20)"), createCell("Khóa chính (PK)", { bold: true, align: AlignmentType.CENTER }), createCell("Mã sinh viên (Định danh duy nhất)")] }),
            new TableRow({ children: [createCell("2", { align: AlignmentType.CENTER }), createCell("HoTen"), createCell("NVARCHAR(100)"), createCell(""), createCell("Họ và tên đầy đủ")] }),
            new TableRow({ children: [createCell("3", { align: AlignmentType.CENTER }), createCell("NgaySinh"), createCell("DATE"), createCell(""), createCell("Ngày tháng năm sinh")] }),
            new TableRow({ children: [createCell("4", { align: AlignmentType.CENTER }), createCell("GioiTinh"), createCell("NVARCHAR(10)"), createCell(""), createCell("Giới tính (Nam/Nữ)")] }),
            new TableRow({ children: [createCell("5", { align: AlignmentType.CENTER }), createCell("Email"), createCell("VARCHAR(100)"), createCell(""), createCell("Thư điện tử liên hệ")] }),
            new TableRow({ children: [createCell("6", { align: AlignmentType.CENTER }), createCell("SoDienThoai"), createCell("VARCHAR(15)"), createCell(""), createCell("Số điện thoại liên lạc")] }),
            new TableRow({ children: [createCell("7", { align: AlignmentType.CENTER }), createCell("MaLop"), createCell("VARCHAR(20)"), createCell("Khóa ngoại (FK)", { align: AlignmentType.CENTER }), createCell("Mã lớp chuyên ngành tham chiếu")] }),
            new TableRow({ children: [createCell("8", { align: AlignmentType.CENTER }), createCell("TrangThai"), createCell("NVARCHAR(50)"), createCell(""), createCell("Trạng thái (Đang học, Bảo lưu, Tốt nghiệp)")] }),
        ]
    }),

    createP("b) Bảng Lớp học phần (tbl_LopHocPhan):", { bold: true, before: 120 }),
    createP("Bảng lưu trữ thông tin về các lớp học phần được mở trong từng học kỳ, được mô tả trong Bảng 3.2."),
    createTableCaption("Bảng 3.2: Cấu trúc dữ liệu bảng Lớp học phần (tbl_LopHocPhan)"),
    new Table({
        width: { size: 100, type: WidthType.PERCENTAGE },
        rows: [
            new TableRow({
                children: [
                    createCell("STT", { width: 10, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Tên trường", { width: 25, bold: true, fill: "EAEAEA" }),
                    createCell("Kiểu dữ liệu", { width: 20, bold: true, fill: "EAEAEA" }),
                    createCell("Khóa", { width: 15, bold: true, align: AlignmentType.CENTER, fill: "EAEAEA" }),
                    createCell("Mô tả ý nghĩa", { width: 30, bold: true, fill: "EAEAEA" }),
                ]
            }),
            new TableRow({ children: [createCell("1", { align: AlignmentType.CENTER }), createCell("MaLopHP", { bold: true }), createCell("VARCHAR(20)"), createCell("Khóa chính (PK)", { bold: true, align: AlignmentType.CENTER }), createCell("Mã lớp học phần")] }),
            new TableRow({ children: [createCell("2", { align: AlignmentType.CENTER }), createCell("MaMon"), createCell("VARCHAR(20)"), createCell("Khóa ngoại (FK)", { align: AlignmentType.CENTER }), createCell("Mã môn học tương ứng")] }),
            new TableRow({ children: [createCell("3", { align: AlignmentType.CENTER }), createCell("MaGV"), createCell("VARCHAR(20)"), createCell("Khóa ngoại (FK)", { align: AlignmentType.CENTER }), createCell("Mã giảng viên phụ trách")] }),
            new TableRow({ children: [createCell("4", { align: AlignmentType.CENTER }), createCell("HocKy"), createCell("INT"), createCell(""), createCell("Học kỳ mở lớp (1, 2, 3)")] }),
            new TableRow({ children: [createCell("5", { align: AlignmentType.CENTER }), createCell("NamHoc"), createCell("VARCHAR(20)"), createCell(""), createCell("Năm học (Ví dụ: 2025-2026)")] }),
            new TableRow({ children: [createCell("6", { align: AlignmentType.CENTER }), createCell("SiSoToiDa"), createCell("INT"), createCell(""), createCell("Sĩ số tối đa cho phép")] }),
        ]
    }),

    createH2("3.2. THIẾT KẾ KIẾN TRÚC HỆ THỐNG VÀ CÔNG NGHỆ ỨNG DỤNG"),
    createH3("3.2.1. Kiến trúc phân tầng của ứng dụng web"),
    createP("Hệ thống được xây dựng theo kiến trúc phân tầng (Multi-tier Architecture) tách biệt rõ ràng giữa tầng hiển thị (Presentation Layer), tầng xử lý nghiệp vụ (Business Logic Layer) và tầng truy cập dữ liệu (Data Access Layer), giúp hệ thống dễ dàng bảo trì, nâng cấp và mở rộng."),
    createP("[CHÈN SƠ ĐỒ KIẾN TRÚC TẠI ĐÂY]", { alignment: AlignmentType.CENTER, italics: true, size: 26, before: 150, after: 60, noIndent: true }),
    createFigureCaption("Hình 3.2: Mô hình kiến trúc phân tầng của ứng dụng web"),

    createH3("3.2.2. Các công nghệ và framework sử dụng"),
    createBullet("Tầng giao diện (Frontend)", "Sử dụng HTML5, CSS3, JavaScript kết hợp framework Bootstrap/Tailwind CSS giúp giao diện thân thiện, tương thích đa thiết bị (Responsive Design)."),
    createBullet("Tầng xử lý (Backend)", "Sử dụng ngôn ngữ hiện đại (Node.js/C# .NET/Python) kết hợp mô hình MVC, cung cấp các API xử lý logic nghiệp vụ an toàn và nhanh chóng."),
    createBullet("Tầng cơ sở dữ liệu (Database)", "Hệ quản trị CSDL quan hệ SQL Server/MySQL đảm bảo lưu trữ an toàn, toàn vẹn và có khả năng phục hồi dữ liệu cao."),
    new Paragraph({ children: [new PageBreak()] }),

    // ==================== CHƯƠNG 4 ====================
    createH1("CHƯƠNG 4: KẾT QUẢ CÀI ĐẶT THỬ NGHIỆM VÀ ĐÁNH GIÁ"),

    createH2("4.1. MÔI TRƯỜNG CÀI ĐẶT VÀ TRIỂN KHAI"),
    createP("Ứng dụng được cài đặt và thử nghiệm trên môi trường phần cứng và phần mềm như sau:"),
    createBullet("Môi trường phần cứng", "Máy chủ thử nghiệm CPU Intel Core i5 thế hệ 11 trở lên, RAM 16GB, ổ cứng SSD NVMe 512GB, đường truyền mạng ổn định."),
    createBullet("Môi trường phần mềm", "Hệ điều hành Windows 11 / Linux Ubuntu, máy chủ web IIS / Node.js runtime, hệ quản trị cơ sở dữ liệu SQL Server / MySQL."),

    createH2("4.2. GIAO DIỆN VÀ KẾT QUẢ THỰC HIỆN CÁC CHỨC NĂNG"),
    createH3("4.2.1. Giao diện Đăng nhập và Bảng điều khiển (Dashboard)"),
    createP("Sau khi đăng nhập thành công với tài khoản quản trị, hệ thống điều hướng người dùng tới Bảng điều khiển tổng quan (Dashboard). Giao diện này cung cấp các biểu đồ thống kê trực quan về tổng số lượng sinh viên, phân bổ theo khoa chuyên ngành và tỷ lệ sinh viên theo các trạng thái học tập (Đang học, Bảo lưu, Tốt nghiệp), được minh họa tại Hình 4.1."),
    createP("[CHÈN ẢNH CHỤP MÀN HÌNH DASHBOARD TẠI ĐÂY]", { alignment: AlignmentType.CENTER, italics: true, size: 26, before: 150, after: 60, noIndent: true }),
    createFigureCaption("Hình 4.1: Giao diện Bảng điều khiển (Dashboard) tổng quan hệ thống"),

    createH3("4.2.2. Giao diện chức năng Quản lý sinh viên và Nhập điểm"),
    createP("Giao diện Quản lý sinh viên cho phép cán bộ dễ dàng tìm kiếm theo Mã sinh viên, Họ tên, Lớp chuyên ngành; hỗ trợ thao tác Thêm mới, Sửa thông tin, Xóa và đặc biệt là tính năng Import/Export danh sách sinh viên qua file Excel giúp tiết kiệm tối đa thời gian thao tác."),
    createP("[CHÈN ẢNH CHỤP MÀN HÌNH QUẢN LÝ SINH VIÊN TẠI ĐÂY]", { alignment: AlignmentType.CENTER, italics: true, size: 26, before: 150, after: 60, noIndent: true }),
    createFigureCaption("Hình 4.2: Giao diện Quản lý danh sách sinh viên và chức năng Excel"),

    createP("Đối với chức năng nhập điểm, giảng viên được phân công có thể trực tiếp nhập điểm chuyên cần, điểm kiểm tra định kỳ và điểm thi kết thúc học phần. Hệ thống tự động tính điểm tổng kết và quy đổi thang điểm chữ theo quy chế đào tạo tín chỉ hiện hành của trường."),
    createP("[CHÈN ẢNH CHỤP MÀN HÌNH NHẬP ĐIỂM TẠI ĐÂY]", { alignment: AlignmentType.CENTER, italics: true, size: 26, before: 150, after: 60, noIndent: true }),
    createFigureCaption("Hình 4.3: Giao diện Nhập và tính toán điểm học phần"),
    new Paragraph({ children: [new PageBreak()] }),

    // ==================== KẾT LUẬN ====================
    createH1("KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN"),
    createH2("1. Kết quả đạt được của đề tài"),
    createP("Sau thời gian nghiên cứu và thực hiện đề tài tốt nghiệp “Xây dựng ứng dụng web quản lý sinh viên Trường Đại học Sovia”, tác giả đã hoàn thành các mục tiêu đề ra:"),
    createBullet("Về mặt lý thuyết", "Nắm vững quy trình nghiệp vụ quản lý đào tạo, quản lý công tác sinh viên theo học chế tín chỉ; củng cố kiến thức phân tích thiết kế hệ thống thông tin bằng UML."),
    createBullet("Về mặt thực nghiệm", "Xây dựng thành công ứng dụng web với đầy đủ các chức năng quản lý cốt lõi: quản lý hồ sơ sinh viên, quản lý môn học, lớp học phần, tính điểm tự động và xuất nhập báo cáo qua Excel nhanh chóng."),
    createBullet("Về tính ứng dụng", "Giao diện phần mềm được thiết kế trực quan, dễ thao tác, đáp ứng tốt nhu cầu thực tế của cán bộ quản lý giáo vụ và giảng viên tại trường."),

    createH2("2. Những hạn chế còn tồn tại"),
    createP("Bên cạnh các kết quả đạt được, hệ thống vẫn còn một số điểm cần tiếp tục hoàn thiện:"),
    createBullet("Chưa tích hợp cổng thông tin sinh viên", "Hiện tại hệ thống mới tập trung cho cán bộ quản trị và giảng viên, chưa mở cổng tự phục vụ để sinh viên tự đăng ký môn học và tra cứu kết quả trực tuyến."),
    createBullet("Chưa tích hợp cổng thanh toán học phí", "Chưa liên kết với các cổng thanh toán điện tử (VNPay, Momo) để quản lý công nợ học phí tự động."),

    createH2("3. Hướng phát triển trong tương lai"),
    createP("Trong thời gian tới, tác giả dự kiến tiếp tục phát triển và hoàn thiện hệ thống theo các định hướng:"),
    createBullet("Mở rộng phân hệ Sinh viên", "Xây dựng cổng thông tin sinh viên trên nền tảng Web và ứng dụng di động (Mobile App) để sinh viên dễ dàng theo dõi kết quả học tập và thông báo từ nhà trường."),
    createBullet("Ứng dụng trí tuệ nhân tạo (AI)", "Tích hợp công cụ phân tích dữ liệu học tập để đưa ra cảnh báo sớm về các sinh viên có nguy cơ bị cảnh cáo học vụ, hỗ trợ cố vấn học tập kịp thời can thiệp."),
    new Paragraph({ children: [new PageBreak()] }),

    // ==================== TÀI LIỆU THAM KHẢO ====================
    createH1("TÀI LIỆU THAM KHẢO"),
    createP("[1] Bộ Giáo dục và Đào tạo (2021), Quy chế đào tạo trình độ đại học (Ban hành kèm theo Thông tư số 08/2021/TT-BGDĐT ngày 18 tháng 3 năm 2021).", { noIndent: true, before: 60, after: 40 }),
    createP("[2] Trường Đại học Sovia (2022), Sổ tay sinh viên và Quy chế đào tạo theo học chế tín chỉ Trường Đại học Sovia, Hà Nội.", { noIndent: true, before: 40, after: 40 }),
    createP("[3] Đoàn Văn Ban (2012), Giáo trình Phân tích và Thiết kế hệ thống thông tin, Nhà xuất bản Khoa học và Kỹ thuật, Hà Nội.", { noIndent: true, before: 40, after: 40 }),
    createP("[4] Nguyễn Văn Ba (2015), Phát triển hệ thống hướng đối tượng với UML 2.0, Nhà xuất bản Đại học Quốc gia Hà Nội.", { noIndent: true, before: 40, after: 40 }),
    createP("[5] Freeman, A. (2020), Pro ASP.NET Core 3: Develop Cloud-Ready Web Applications Using MVC, Blazor, and Razor Pages, 8th Edition, Apress.", { noIndent: true, before: 40, after: 40 }),
    createP("[6] MDN Web Docs (2024), JavaScript, HTML and CSS Reference Guides, Mozilla Developer Network, https://developer.mozilla.org.", { noIndent: true, before: 40, after: 40 }),
];

// Document header: Page Number in Header Centered
const standardHeader = new Header({
    children: [
        new Paragraph({
            alignment: AlignmentType.CENTER,
            children: [
                new TextRun({
                    children: [PageNumber.CURRENT],
                    font: "Times New Roman",
                    size: 26,
                }),
            ],
        }),
    ],
});

const emptyHeader = new Header({
    children: [],
});

const doc = new Document({
    features: {
        updateFields: true,
    },
    styles: {
        default: {
            document: {
                run: {
                    font: "Times New Roman",
                    size: 28, // 14pt
                    color: "000000",
                },
                paragraph: {
                    spacing: {
                        line: 360, // 1.5 lines
                        before: 60,
                        after: 60,
                    },
                    alignment: AlignmentType.JUSTIFIED,
                },
            },
        },
        paragraphStyles: [
            {
                id: "Heading1",
                name: "Heading 1",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    font: "Times New Roman",
                    size: 32, // 16pt
                    bold: true,
                    color: "000000",
                },
                paragraph: {
                    spacing: { before: 200, after: 140, line: 360 },
                    alignment: AlignmentType.CENTER,
                },
            },
            {
                id: "Heading2",
                name: "Heading 2",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    font: "Times New Roman",
                    size: 28, // 14pt
                    bold: true,
                    color: "000000",
                },
                paragraph: {
                    spacing: { before: 160, after: 60, line: 360 },
                    alignment: AlignmentType.LEFT,
                },
            },
            {
                id: "Heading3",
                name: "Heading 3",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    font: "Times New Roman",
                    size: 28, // 14pt
                    bold: true,
                    italics: true,
                    color: "000000",
                },
                paragraph: {
                    spacing: { before: 120, after: 40, line: 360 },
                    alignment: AlignmentType.LEFT,
                },
            },
            {
                id: "Heading4",
                name: "Heading 4",
                basedOn: "Normal",
                next: "Normal",
                quickFormat: true,
                run: {
                    font: "Times New Roman",
                    size: 28, // 14pt
                    italics: true,
                    color: "000000",
                },
                paragraph: {
                    spacing: { before: 120, after: 40, line: 360 },
                    alignment: AlignmentType.LEFT,
                },
            },
        ],
    },
    sections: [
        // SECTION 1: FRONT MATTER (Trang bìa không hiện số, từ trang 2 trở đi hiện số trang ở đỉnh giữa)
        {
            properties: {
                page: {
                    size: PAGE_SIZE_A4,
                    margin: MARGINS_STANDARD,
                    differentFirstPageHeaderFooter: true,
                },
            },
            headers: {
                first: emptyHeader,      // Bìa không có số trang
                default: standardHeader, // Trang 2, 3, 4, 5, 6 đều có số trang ở giữa trên đỉnh
            },
            children: frontMatterChildren,
        },
        // SECTION 2: BODY MATTER (Từ Chương 1 trở đi, số trang bắt đầu tính từ 1)
        {
            properties: {
                page: {
                    size: PAGE_SIZE_A4,
                    margin: MARGINS_STANDARD,
                    pageNumbers: { start: 1 },
                },
            },
            headers: {
                default: standardHeader, // Đánh số trang 1, 2, 3... ở giữa trên đỉnh
            },
            children: bodyMatterChildren,
        },
    ],
});

const outputPath = path.join(__dirname, "DO_AN_TOT_NGHIEP_CHUAN_HAUI.docx");

Packer.toBuffer(doc).then((buffer) => {
    fs.writeFileSync(outputPath, buffer);
    console.log("Generated clean docx successfully:", outputPath);
}).catch(err => {
    console.error("Error creating document:", err);
});
