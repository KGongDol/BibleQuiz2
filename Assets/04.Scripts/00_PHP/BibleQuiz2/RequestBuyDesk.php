<?php

    include("../dbconn.php");

    $userNo  = $_POST['Input_UserNo'];
    $price   = $_POST['Input_Price'];
    $payment = $_POST['Input_Payment'];

    $sql = "SELECT * FROM BG_User WHERE no = '$userNo' ";
    $result = mysqli_query($con, $sql );
    $userData =mysqli_fetch_assoc($result);

    $curDeskCount = $userData['deskCount'];
    $userTalent = $userData['talent'];
    $userHeart = $userData['heart'];

    if($curDeskCount < 14)
    {
        if($payment == 0)
        {
            $userMoney = $userTalent;        
        }
        else if($payment == 1)
        {
            $userMoney = $userHeart;
        }

        if($userMoney >= $price)
        {
            $newDeskCount = $curDeskCount + 1;
            $userMoney -= $price;
            $result = null;
            
            if($payment == 0)
            {
                $sql = "UPDATE BG_User SET deskCount = '$newDeskCount', talent = '$userMoney' WHERE no = '$userNo' ";
                $result = mysqli_query($con, $sql);
            }
            else if($payment == 1)
            {
                $sql = "UPDATE BG_User SET deskCount = '$newDeskCount', heart = '$userMoney' WHERE no = '$userNo' ";
                $result = mysqli_query($con, $sql );
            }

            if($result != null)
            {
                echo "Success";
            }
        }
    }


?>