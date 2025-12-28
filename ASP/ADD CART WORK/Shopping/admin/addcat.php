<?php

include("header.php");

if(isset($_POST['add']))
{
    $category_name = $_POST['cate_name'];
    //echo "<script>alert('$category_name');</script>";
    $insert = "INSERT INTO category(cat_name) VALUES('".$category_name."')";
    $run = mysqli_query($conn, $insert);

    if($run)
    {
        echo "<script>alert('Cateory Added Successfully');</script>";
    }
    else
    {
        echo "<script>alert('Cateory Not Added');</script>";
    }

}
?>

<section id="main-content">
          <section class="wrapper">

              <div class="row">
                  <div class="col-lg-12">
                      <section class="panel">
                          <header class="panel-heading">
                              Add Category
                          </header>
                          <div class="panel-body">
                              <form  method="post">
                                  <div class="form-group">
                                      <label for="exampleInputEmail1">Category Name</label>
                                      <input type="text" class="form-control"  placeholder="Enter Category" name="cate_name">
                                  </div>
                                <input type="submit" class="btn btn-dark" name="add">
                                <a href="showcat.php" class="btn btn-dark">Show</a>
                              </form>

                          </div>             
                      </section>
                  </div>
                 
              </div>
          
          
          </section>
      </section>





<?php

include("footer.php")

?>
