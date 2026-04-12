<?php

    include('../dbconn.php');

    $commuNo = $_POST['Input_CommuNo'];

    $datetime = date('Y-m-d H:i:s', time());


    $sql = "SELECT * FROM BG_Apply WHERE apply_communityid = '$commuNo' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);
    $index = 0;
    for($i =0; $i< $count; $i++)
    {
        $tempRow = mysqli_fetch_assoc($result);
        
        // 3일 지난 신청서 삭제
        $applyDate = $tempRow['apply_datetime'];
        $diff = strtotime($datetime) - strtotime($applyDate);
        $day = floor($diff/86400);
        if($day >= 3)
        {
            $applyNo = $tempRow['apply_no'];
            $sql ="DELETE FROM BG_Apply WHERE apply_no = '$applyNo'";
            mysqli_query($con, $sql);
            continue;
        }

        // 이미 다른 공동체 가입되어 있는 유저꺼 삭제
        $userNo = $tempRow['apply_applicant'];
        $sql = "SELECT * FROM BG_User WHERE no = '$userNo'";
        $userResult = mysqli_query($con, $sql);
        $userRow = mysqli_fetch_assoc($userResult);
        $userChurch = $userRow['church'];
        if($userChurch > 1)
        {
            $sql = "DELETE FROM BG_Apply WHERE apply_applicant = '$userNo' ";
            mysqli_query($con,$sql);
            continue;
        }
        $row[$index] = $tempRow;
        
        // 의상 정보 가져오기
        $ownerId = $row[$index]['apply_applicant'];
        $sql = "SELECT * FROM BG_UserItem, BG_ItemData WHERE BG_UserItem.useritem_itemid = BG_ItemData.item_no AND BG_UserItem.useritem_ownerid = '$ownerId' AND BG_UserItem.useritem_equip = 1 ";
        $result2 = mysqli_query($con, $sql);
        $count2 = mysqli_num_rows($result2);

        for($j = 0; $j < $count2; $j++)
        {
            $row2[$j] = mysqli_fetch_assoc($result2);
            $row[$index]['item'][$j] = $row2[$j];
        }

        $sql = "SELECT * FROM BG_User WHERE no = '$ownerId' ";
        $result3 = mysqli_query($con, $sql);
        $row3 = mysqli_fetch_assoc($result3);
        $row[$index]['user'] = $row3;
        $index++;
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

    mysqli_close($con);
?>