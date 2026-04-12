<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $keySkinId = $_POST['Input_KeySkinId'];

    $payment = $_POST['Input_Payment'];
    $price = $_POST['Input_Price'];

    $sql = "SELECT * FROM BG_User WHERE no = '$userNo' ";
    $result = mysqli_query($con, $sql );
    $userData =mysqli_fetch_assoc($result);

    $userTalent = $userData['talent'];
    $userHeart = $userData['heart'];

    $items = "$.keyboard";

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
            $sql = "UPDATE BG_User SET talent = '$userMoney', items = JSON_ARRAY_APPEND(items,'$items', '$keySkinId') WHERE no = '$userNo' ";
            $result = mysqli_query($con, $sql);
        }
        else if($payment == 1)
        {
            $sql = "UPDATE BG_User SET heart = '$userMoney', items = JSON_ARRAY_APPEND(items,'$items', '$keySkinId') WHERE no = '$userNo' ";
            $result = mysqli_query($con, $sql );
        }

        if($result != null)
        {
            echo "Success";
        }
    }
?>