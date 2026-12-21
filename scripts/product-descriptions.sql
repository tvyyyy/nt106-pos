-- PostgreSQL UTF-8. Run with psql -v ON_ERROR_STOP=1 after backing up.
BEGIN;
SET LOCAL lock_timeout = '5s';
CREATE TEMP TABLE menu_copy (id integer PRIMARY KEY, name text NOT NULL, description varchar(200) NOT NULL) ON COMMIT DROP;
INSERT INTO menu_copy VALUES
    (3, N'Trà sữa trân châu', N'Trà sữa béo nhẹ, điểm thêm trân châu dai mềm.'),
    (4, N'Trà sữa matcha', N'Vị matcha hơi chát, dịu lại trong nền sữa béo.'),
    (5, N'Trà đào cam sả', N'Đào ngọt thơm, cam chua nhẹ và hương sả thanh mát.'),
    (6, N'Trà vải', N'Trà thanh nhẹ, thơm hương vải chín.'),
    (8, N'Trà sữa trân châu đường đen', N'Trà sữa cùng trân châu dai và đường đen thơm đậm.'),
    (9, N'Trà sữa truyền thống', N'Vị trà đậm vừa, quyện cùng sữa ngọt dịu.'),
    (10, N'Hồng trà sữa', N'Hồng trà thơm đậm, hậu vị sữa mềm và béo.'),
    (11, N'Trà sữa khoai môn', N'Khoai môn thơm bùi, vị sữa ngọt nhẹ.'),
    (12, N'Trà sữa Thái xanh', N'Trà Thái xanh thơm đặc trưng, vị sữa béo dịu.'),
    (13, N'Trà sữa oolong nướng', N'Oolong thơm hương rang, hậu trà ấm và dịu.'),
    (14, N'Trà sữa socola', N'Socola đậm vị hòa cùng trà sữa béo mịn.'),
    (15, N'Trà vải hoa hồng', N'Vải ngọt thanh và hương hoa hồng thoảng nhẹ.'),
    (16, N'Trà dâu tằm', N'Dâu tằm chua ngọt trên nền trà thanh.'),
    (17, N'Trà chanh dây', N'Hương chanh dây nổi bật, vị chua tươi mát.'),
    (18, N'Trà xoài nhiệt đới', N'Xoài chín thơm ngọt, cân bằng với vị trà dịu.'),
    (19, N'Trà ổi hồng', N'Ổi hồng thơm nhẹ, vị trà thanh và mát.'),
    (20, N'Cà phê sữa đá', N'Cà phê đậm đà, sữa ngọt béo và đá mát lạnh.'),
    (21, N'Cà phê đen đá', N'Vị cà phê rang đậm, đắng rõ và hậu vị dài.'),
    (22, N'Bạc xỉu', N'Nhiều sữa, ít cà phê, vị béo ngọt dễ uống.'),
    (23, N'Cà phê muối', N'Vị mặn nhẹ làm dịu nét đắng của cà phê.'),
    (24, N'Cappuccino', N'Espresso hòa cùng sữa nóng và lớp bọt sữa dày.'),
    (25, N'Cold brew cam', N'Cà phê ủ lạnh êm dịu, thơm hương cam tươi.'),
    (26, N'Americano sữa', N'Americano thêm sữa, vị cà phê nhẹ và mượt.'),
    (27, N'Latte', N'Espresso và sữa mịn, vị béo dịu, ít đắng.'),
    (28, N'Americano', N'Espresso pha loãng, vị thanh, hậu đắng nhẹ.'),
    (29, N'Cortado', N'Espresso và sữa cân bằng, giữ rõ vị cà phê.'),
    (30, N'Espresso', N'Cà phê cô đọng, hương rang đậm và hậu vị lâu.'),
    (31, N'Chocolate nóng', N'Socola nóng thơm đậm, vị ngọt ấm và sánh mịn.'),
    (32, N'Ca cao', N'Ca cao thơm bùi, đắng nhẹ xen vị ngọt.'),
    (33, N'Matcha đá xay', N'Matcha thơm vị trà xanh, xay mịn cùng đá.'),
    (34, N'Socola đá xay', N'Socola đậm đà, kết cấu đá xay mịn lạnh.'),
    (35, N'Cookie & Cream đá xay', N'Bánh quy giòn vụn quyện cùng kem và đá xay.'),
    (36, N'Xoài đá xay', N'Vị xoài chín ngọt thơm, mát lạnh và sánh.'),
    (37, N'Dâu đá xay', N'Dâu chua ngọt, xay mịn cùng đá lạnh.'),
    (38, N'Cà phê đá xay', N'Cà phê thơm đậm trong lớp đá xay mịn.'),
    (39, N'Trà đen', N'Trà đen đậm vị, hơi chát và ngọt hậu.'),
    (40, N'Trà xanh nhài', N'Trà xanh thanh dịu, thoảng hương hoa nhài.'),
    (41, N'Oolong', N'Trà oolong thơm nhẹ, vị tròn và ngọt hậu.'),
    (42, N'Trà gạo lứt', N'Gạo lứt thơm bùi, vị trà nhẹ nhàng.'),
    (43, N'Sữa chua trân châu', N'Sữa chua dịu mát kết hợp trân châu dai mềm.'),
    (44, N'Sữa chua dâu', N'Sữa chua sánh mịn, nổi bật vị dâu chua ngọt.'),
    (45, N'Sữa tươi trân châu đường đen', N'Sữa tươi béo nhẹ cùng trân châu đường đen.'),
    (46, N'Yakult đào', N'Yakult chua ngọt, quyện hương đào chín.'),
    (47, N'Sữa chua xoài', N'Xoài thơm ngọt cân bằng vị chua dịu của sữa.');

LOCK TABLE "Products" IN SHARE ROW EXCLUSIVE MODE;
DO $$
DECLARE mismatches text;
BEGIN
    SELECT string_agg(format('%s: %s / %s', m.id, m.name, coalesce(p."ProductName", '<missing>')), ', ')
    INTO mismatches FROM menu_copy m LEFT JOIN "Products" p ON p."ProductID" = m.id
    WHERE p."ProductName" COLLATE "C" IS DISTINCT FROM m.name;
    IF mismatches IS NOT NULL OR (SELECT count(*) FROM menu_copy) <> 44 THEN
        RAISE EXCEPTION 'Catalog mismatch: %', mismatches;
    END IF;
END $$;
ALTER TABLE "Products" ADD COLUMN IF NOT EXISTS "Description" varchar(200) NULL;
UPDATE "Products" p SET "Description" = m.description
FROM menu_copy m WHERE p."ProductID" = m.id AND p."ProductName" = m.name
AND p."Description" IS DISTINCT FROM m.description;
COMMIT;
