<?php
    include("../dbconn.php");

    $userId = $_POST['Input_userId'];

    $sql = "SELECT no FROM BG_User WHERE id = '$userId' ";
    $result= mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);
    $userNo = $row['no'];
    $row = null;
    
    $sql = "SELECT * FROM BG_UserItem, BG_ItemData WHERE BG_UserItem.useritem_itemid = BG_ItemData.item_no AND useritem_ownerid = '$userNo' ORDER BY BG_ItemData.item_payment ASC, BG_ItemData.item_price ASC";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);
    
    for($i =0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['data'] = $row;

    if($row != null || $count == 0)
    {
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "\n";
        echo "Success";
    }
    mysqli_close($con);
?>
