<?php
    include('../dbconn.php');

    $userNo = $_POST['Input_UserNo'];
    $clothId = $_POST['Input_ClothId'];

    $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '$clothId', useritem_ownerid = '$userNo', useritem_equip = 0";
    $result =mysqli_query($con, $sql);

    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>