<?php

include("header.php");

?>

<section class="section my-5" id="men">
        <div class="container">
            <div class="row">
                <div class="col-lg-6">
                    <div class="section-heading">
                    <?php
                    if(isset($_GET['id']))
                    {
                        $id = $_GET['id'];
                        $show = "SELECT * FROM category where cat_id='".$id."'";
                        $show_query = mysqli_query($conn, $show);
                        while($row=mysqli_fetch_array($show_query))
                        {
                    
                           
                            ?>
                        <h2><?php echo $row['cat_name']; ?>'s Latest</h2>
                        <?php
                            }
                        }
                            ?>
                    </div>
                </div>
            </div>
        </div>
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="men-item-carousel">
                        <div class="owl-men-item owl-carousel">
                        <?php
                    if(isset($_GET['id']))
                    {
                        $id = $_GET['id'];
                        $show1 = "SELECT * FROM product where pro_catfk='".$id."'";
                        $query = mysqli_query($conn, $show1);
                        while($row=mysqli_fetch_array($query))
                        {
                    
                           
                            ?>
                            <div class="item">
                                <div class="thumb">
                                    <div class="hover-content">
                                        <ul>
                                            <li><a href="singlepro.php?id=<?php echo $row['pro_id']; ?>"><i class="fa fa-eye"></i></a></li>
                                           
                                            <li><a href="single-product.html"><i class="fa fa-shopping-cart"></i></a></li>
                                        </ul>
                                    </div>
                                    <img src="admin/images/<?php echo $row['pro_img']; ?>" alt="">
                                </div>
                                <div class="down-content">
                                    <h4><?php echo $row['pro_name']; ?></h4>
                                    <span>$<?php echo $row['pro_price']; ?></span>
                                   
                                </div>
                            </div>
                            <?php
                            }
                        }
                            ?>  
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
<?php

include("footer.php");

?>