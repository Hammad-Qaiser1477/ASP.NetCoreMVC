<?php

include("header.php");

?>


 <!--main content start-->
 <section id="main-content">
          <section class="wrapper">
              <div class="row">
                  <div class="col-lg-12">
                      <section class="panel">
                          <header class="panel-heading">CATEGORY TABLE</header>
                          
                          <table class="table table-striped table-advance table-hover">
                           <tbody>
                            
                              <tr>
                                 <th><i class="icon_profile"></i> ID</th>
                                 <th><i class="icon_calendar"></i> Name</th>
                                 <th><i class="icon_calendar"></i> Price</th>
                                 <th><i class="icon_calendar"></i> Description</th>
                                 <th><i class="icon_calendar"></i> Category</th>
                                 <th><i class="icon_calendar"></i> Image</th>
                                 <th><i class="icon_cogs"></i> Action</th>
                              </tr>
                              <?php
                            $show = "SELECT * FROM productdetails";
                            $show_query = mysqli_query($conn, $show);
                            while($row=mysqli_fetch_array($show_query))
                            {
                            ?>
                              <tr>
                                 <td><?php echo $row['pro_id']; ?></td>
                                 <td><?php echo $row['pro_name']; ?></td>
                                 <td><?php echo $row['pro_price']; ?></td>
                                 <td><?php echo $row['pro_desc']; ?></td>
                                 <td><?php echo $row['cat_name']; ?></td>
                                 <td><img src="images/<?php echo $row['pro_img']; ?>" class="img-thumbnail" width="60" alt=""> </td>
                                 <td>
                                  <div class="btn-group">
                                      <a class="btn btn-primary" href="#"><i class="icon_plus_alt2"></i></a>
                                      <a class="btn btn-danger" href="#"><i class="icon_close_alt2"></i></a>
                                  </div>
                                  </td>
                              </tr>  
                              <?php
                            }
                            ?>
                           </tbody>
                        </table>
                      </section>
                  </div>
              </div>
              <!-- page end-->
          </section>




<?php

include("footer.php")

?>
