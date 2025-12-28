<?php

include("header.php");

?>


<div class="page-heading" id="top">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <div class="inner-content">
                        <h2>Single Product Page</h2>
                      
                    </div>
                </div>
            </div>
        </div>
    </div>
<section class="section mt-5" id="product">
        <div class="container my-5">
            <div class="row my-5">


            <?php

                 if(isset($_GET["id"]))
                 {
                    $pid=$_GET["id"];
                    $q="SELECT * FROM productdetails where pro_id ='".$pid."'";
                    $query = mysqli_query($conn, $q);
                    while($row=mysqli_fetch_array($query))
                    {
                

?>
                <div class="col-lg-6">
                <div class="left-images">
                    <img src="admin/images/<?php echo $row['pro_img']; ?>" alt="">
                 
                </div>
            </div>
            <div class="col-lg-6">
                <div class="right-content">
                    <h4><?php echo $row['pro_name']; ?></h4>
                    <span class="price">$<?php echo $row['pro_price']; ?></span>
                    <ul class="stars">
                        <li><i class="fa fa-star"></i></li>
                        <li><i class="fa fa-star"></i></li>
                        <li><i class="fa fa-star"></i></li>
                        <li><i class="fa fa-star"></i></li>
                        <li><i class="fa fa-star"></i></li>
                    </ul>
                    <span><?php echo $row['pro_desc']; ?></span>
                    <div class="quote">
                        <i class="fa fa-quote-left"></i><p><?php echo $row['cat_name']; ?></p>
                    </div>
                    <div class="quantity-content">
                        <div class="left-content">
                            <h6>Product Quantity</h6>
                        </div>
                        <div class="right-content">
                            <div class="quantity buttons_added">
                                <input type="button" value="-" class="minus"><input type="number" step="1" min="1" max="" name="quantity" value="1" title="Qty" class="input-text qty text" size="4" pattern="" inputmode=""><input type="button" value="+" class="plus">
                            </div>
                        </div>
                    </div>
                    <div class="total">
                       
                    
                        <div class="main-border-button"><a href="#">Add To Cart</a></div>
                    </div>
                </div>
            </div>

            <?php
                            }
                        }
                            ?>


            </div>
        </div>
    </section>




<?php

include("footer.php");

?>