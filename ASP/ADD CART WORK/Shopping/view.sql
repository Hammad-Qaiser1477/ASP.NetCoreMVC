-- -------product and category view

create view pro_details
as
select pro_id,pro_name,pro_price,pro_desc,pro_img,cat_name
from Product
join Category
on Product.catid_fk=Category.cat_id;





