<?php
    include("../dbconn.php");

    $thisMonth = date("Y-m");

    $userNo = $_POST['Input_UserNo'];

    $sql = "SELECT * FROM BG_Receipt WHERE receipt_userNo = '$userNo' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    $amountPayment = 0;
    for($i = 0; $i < $count; $i++)
    {
        $row = mysqli_fetch_assoc($result);
        
        $purchaseDate = $row['receipt_datetime'];
        $yearMonth = date("Y-m", strtotime($purchaseDate));

        if($yearMonth == $thisMonth)
        {
            $amountPayment += $row['receipt_price'];
        }
    }

    $JSON['data']['PaymentAmount'] = $amountPayment;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "Success";
?>