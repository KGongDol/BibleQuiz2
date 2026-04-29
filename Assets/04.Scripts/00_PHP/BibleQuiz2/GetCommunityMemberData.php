<?php
    
    include("../dbconn.php");

    $commu_No = $_POST['Input_CommuNo'];
    $sql ="SELECT * FROM BG_User WHERE church = '$commu_No' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);

        $ownerId = $row[$i]['no'];
        // 의상 정보 가져오기
        $sql = "SELECT * FROM BG_UserItem, BG_ItemData WHERE BG_UserItem.useritem_itemid = BG_ItemData.item_no AND BG_UserItem.useritem_ownerid = '$ownerId' AND BG_UserItem.useritem_equip = 1 ";
        $result2 = mysqli_query($con, $sql);
        $count2 = mysqli_num_rows($result2);

        for($j = 0; $j < $count2; $j++)
        {
            $row2[$j] = mysqli_fetch_assoc($result2);
            $row[$i]['item'][$j] = $row2[$j];
        }
    }

    $JSON['data'] = $row;
    $output=json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>