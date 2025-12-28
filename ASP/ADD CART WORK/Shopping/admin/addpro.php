<?php

include("header.php");

?>
<?php

if(isset($_POST["addpro"]))
{
    $name = $_POST["name"];
    $price = $_POST["price"];
    $description = $_POST["desc"];
    $category = $_POST["category"];
    $image = $_FILES["img"]["name"];
    $temp_loc = $_FILES["img"]["tmp_name"];
    $image_path = "images/".$image;

    if(move_uploaded_file($temp_loc,$image_path))
    {
       $q="INSERT INTO product(pro_name,pro_desc,pro_price,pro_img,pro_catfk) values('".$name."','".$description."','".$price."','".$image."','".$category."')";
       $run = mysqli_query($conn, $q);

       if($run)
       {
           echo "<script>alert('Product Added Successfully');</script>";
       }
       else
       {
           echo "<script>alert('Product Not Added');</script>";
       }

    }
  else{
    echo "<script>alert('Image not Moved');</script>";
  }

}
?>

<section id="main-content">
          <section class="wrapper">

              <div class="row">
                  <div class="col-lg-12">
                      <section class="panel">
                          <header class="panel-heading">
                              Add Product
                          </header>
                          <div class="panel-body">
                              <form  method="post" enctype="multipart/form-data">
                                  <div class="form-group">
                                      <label for="exampleInputEmail1"> Product Name</label>
                                      <input type="text" class="form-control"  placeholder="Enter Name" name="name">
                                  </div>
                                  <div class="form-group">
                                      <label for="exampleInputEmail1"> Product Price</label>
                                      <input type="text" class="form-control"  placeholder="Enter Price" name="price">
                                  </div>
                                  <div class="form-group">
                                      <label for="exampleInputEmail1"> Product Desciption</label>
                                      <input type="text" class="form-control"  placeholder="Enter Desciption" name="desc">
                                  </div>
                                  <div class="form-group">
                                      <label for="exampleInputEmail1"> Product category</label>
                                     <select class="form-control" name="category">

                                     <option value="">Choose Category</option>

                                     <?php
                            $show = "SELECT * FROM category";
                            $show_query = mysqli_query($conn, $show);
                            while($row=mysqli_fetch_array($show_query))
                            {
                            ?>
                                        <option value="<?php  echo $row["cat_id"]   ?>"><?php  echo $row["cat_name"]   ?></option>

                                        <?php
                            }
                            ?>
                                     </select>
                                  </div>
                                  <div class="form-group">
                                      <label for="exampleInputEmail1"> Product Image</label>
                                      <input type="file" class="form-control"  placeholder="Enter Category" name="img">
                                  </div>
                                <input type="submit" class="btn btn-dark" name="addpro">
                             
                              </form>

                          </div>             
                      </section>
                  </div>
                 
              </div>
          
          
          </section>
      </section>







<?php

include("footer.php");

?>
