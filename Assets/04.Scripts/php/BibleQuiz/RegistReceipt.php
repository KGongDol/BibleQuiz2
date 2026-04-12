<?php
    include("../dbconn.php");

    $userNo         = $_POST['Input_UserNo'];

    $productId      = $_POST['Input_ProductId'];
    $price          = $_POST['Input_Price'];
    $receiptCode    = $_POST['Input_ReceiptCode'];
    $platform       = $_POST['Input_Platform'];

    $sql = "INSERT INTO BG_Receipt SET receipt_userNo = '$userNo', 
                                        receipt_productId = '$productId', 
                                        receipt_price = '$price', 
                                        receipt_code = '$receiptCode', 
                                        receipt_platform = '$platform' ";
    $result = mysqli_query($con,$sql);
    if($result != null)
    {
        echo "Success";
    }
?>