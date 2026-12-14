-- Chỉ bổ sung dữ liệu còn trống cho các đầu sách cũ khớp tên.
SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Books TABLE(Title nvarchar(200), Author nvarchar(150), Category nvarchar(100));
    INSERT @Books VALUES
    (N'Nhà Giả Kim số 12',N'Paulo Coelho',N'Văn học'),
    (N'Đi Tìm Lẽ Sống',N'Viktor E. Frankl',N'Tâm lý học'),
    (N'Đắc Nhân Tâm',N'Dale Carnegie',N'Kỹ năng sống'),
    (N'Totto-chan: Cô Bé Bên Cửa Sổ',N'Tetsuko Kuroyanagi',N'Thiếu nhi'),
    (N'Hoàng Tử Bé',N'Antoine de Saint-Exupéry',N'Thiếu nhi'),
    (N'Sapiens: Lược Sử Loài Người',N'Yuval Noah Harari',N'Lịch sử'),
    (N'Tuổi Trẻ Đáng Giá Bao Nhiêu?',N'Rosie Nguyễn',N'Kỹ năng sống'),
    (N'Những Người Khốn Khổ',N'Victor Hugo',N'Văn học'),
    (N'Cà Phê Cùng Tony',N'Tony Buổi Sáng',N'Kỹ năng sống'),
    (N'Chiến Binh Cầu Vồng',N'Andrea Hirata',N'Văn học'),
    (N'Người Đàn Ông Mang Tên Ove',N'Fredrik Backman',N'Văn học'),
    (N'Giết Con Chim Nhại',N'Harper Lee',N'Văn học'),
    (N'Chuông Nguyện Hồn Ai',N'Ernest Hemingway',N'Văn học'),
    (N'Tôi Thấy Hoa Vàng Trên Cỏ Xanh',N'Nguyễn Nhật Ánh',N'Văn học'),
    (N'Thép Đã Tôi Thế Đấy',N'Nikolai Ostrovsky',N'Văn học'),
    (N'Tư Duy Phản Biện – Zoe McKey',N'Zoe McKey',N'Kỹ năng sống');

    INSERT dbo.Authors(Name)
    SELECT DISTINCT b.Author FROM @Books b
    JOIN dbo.Products p ON LTRIM(RTRIM(p.Name))=b.Title
    WHERE p.AuthorId IS NULL AND NOT EXISTS(SELECT 1 FROM dbo.Authors a WHERE a.Name=b.Author);

    UPDATE p SET AuthorId=COALESCE(p.AuthorId,a.Id), CategoryId=COALESCE(p.CategoryId,c.Id)
    FROM dbo.Products p
    JOIN @Books b ON LTRIM(RTRIM(p.Name))=b.Title
    JOIN (SELECT Name, MIN(Id) Id FROM dbo.Authors GROUP BY Name HAVING COUNT(*)=1) a ON a.Name=b.Author
    JOIN dbo.Categories c ON c.Name=b.Category
    WHERE p.AuthorId IS NULL OR p.CategoryId IS NULL;
    -- Lời giới thiệu do cửa hàng biên soạn, giữ nguyên nội dung đã có.
    DECLARE @Intro TABLE(Title nvarchar(200), Summary nvarchar(1000));
    INSERT @Intro VALUES
    (N'Nhà Giả Kim số 12', N'Từ một giấc mơ lặp lại, chàng chăn cừu Santiago lên đường tìm kho báu. Những cuộc gặp dọc đường khiến cậu phải tự hỏi mình sẵn lòng đánh đổi điều gì để theo đuổi ước mơ.'),
    (N'Đi Tìm Lẽ Sống', N'Viktor Frankl kể lại những năm tháng trong trại tập trung và suy ngẫm về khả năng tìm thấy ý nghĩa ngay cả khi con người có rất ít quyền lựa chọn.'),
    (N'Đắc Nhân Tâm', N'Qua những tình huống giao tiếp trong công việc và đời thường, Dale Carnegie bàn về cách lắng nghe, ghi nhận nỗ lực của người khác và góp ý mà vẫn giữ được sự tôn trọng.'),
    (N'Totto-chan: Cô Bé Bên Cửa Sổ', N'Ở trường Tomoe, những toa tàu cũ trở thành lớp học. Một cô bé tò mò tìm thấy người thầy chịu ngồi nghe mình kể chuyện và một nơi được tự do khám phá.'),
    (N'Hoàng Tử Bé', N'Giữa sa mạc, một phi công gặp cậu bé đến từ hành tinh nhỏ. Qua câu chuyện về bông hồng, con cáo và những chuyến đi, cậu đặt ra những câu hỏi giản dị về tình bạn và trách nhiệm.'),
    (N'Sapiens: Lược Sử Loài Người', N'Từ cuộc sống săn bắt hái lượm đến những xã hội rộng lớn, Yuval Noah Harari đưa ra cách lý giải của mình về vai trò của ngôn ngữ, niềm tin và sự hợp tác trong lịch sử loài người.'),
    (N'Tuổi Trẻ Đáng Giá Bao Nhiêu?', N'Rosie Nguyễn kể về việc tự học, đi xa và lựa chọn công việc qua những trải nghiệm của mình. Cuốn sách dành cho người trẻ đang cân nhắc cách sử dụng thời gian và bắt đầu thử điều mới.'),
    (N'Những Người Khốn Khổ', N'Cuộc đời Jean Valjean đan xen với số phận những con người nghèo khó ở Pháp thế kỷ XIX. Victor Hugo đặt lòng trắc ẩn trước những phán xét của luật pháp và xã hội.'),
    (N'Cà Phê Cùng Tony', N'Tập tản văn với giọng kể gần gũi, đôi lúc hóm hỉnh, xoay quanh những thói quen học tập, cách làm việc và tinh thần chủ động của người trẻ.'),
    (N'Chiến Binh Cầu Vồng', N'Tại một ngôi trường nghèo trên đảo Belitung, mười đứa trẻ và những người thầy cô của mình cùng giữ cho lớp học tiếp tục mở cửa. Một câu chuyện về tình bạn và ước mơ được học.'),
    (N'Người Đàn Ông Mang Tên Ove', N'Ove có nguyên tắc cho gần như mọi việc trong khu phố. Khi một gia đình mới chuyển đến, những lần nhờ vả tưởng chừng phiền phức dần mở ra câu chuyện phía sau vẻ ngoài cáu kỉnh của ông.'),
    (N'Giết Con Chim Nhại', N'Dưới góc nhìn của cô bé Scout, đời sống một thị trấn miền Nam nước Mỹ thay đổi khi cha cô nhận bào chữa cho một người đàn ông da đen. Câu chuyện đặt ra những câu hỏi về định kiến và lòng can đảm.'),
    (N'Chuông Nguyện Hồn Ai', N'Trong vài ngày giữa nội chiến Tây Ban Nha, Robert Jordan gắn bó với một nhóm du kích và gặp María. Tình yêu, nghĩa vụ và nỗi sợ mất mát cùng hiện diện trong quãng thời gian ngắn ngủi ấy.'),
    (N'Tôi Thấy Hoa Vàng Trên Cỏ Xanh', N'Qua lời kể của Thiều, tuổi thơ ở làng quê hiện lên với những trò chơi, bí mật và cả những lần ghen tị với em trai. Nguyễn Nhật Ánh kể về tình anh em bằng những chi tiết rất đỗi đời thường.'),
    (N'Thép Đã Tôi Thế Đấy', N'Tiểu thuyết theo chân Pavel Korchagin từ thời niên thiếu qua những biến động xã hội, khi niềm tin và lý tưởng của anh liên tục bị thử thách bởi hoàn cảnh và bệnh tật.'),
    (N'Tư Duy Phản Biện – Zoe McKey', N'Bạn dựa vào đâu để tin một nhận định? Cuốn sách gợi cách xem xét giả định, đặt câu hỏi trước các luồng thông tin và cân nhắc nhiều góc nhìn trước khi quyết định.');
    UPDATE p SET Description=i.Summary
    FROM dbo.Products p JOIN @Intro i ON LTRIM(RTRIM(p.Name))=i.Title
    WHERE p.Description IS NULL;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
