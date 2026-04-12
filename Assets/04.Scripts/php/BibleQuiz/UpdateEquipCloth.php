<?php
    include("../dbconn.php");

    // 유저 넘버 받기
    $userNo = $_POST['Input_userNo'];

    // 유저 아이템 넘버 받기
    $itemCount = $_POST['Input_count'];

    $eyeColor = $_POST['Input_eyeColor'];
    $lipColor = $_POST['Input_lipColor'];
    $skinColor = $_POST['Input_skinColor'];
    $selGender = $_POST['Input_SelGender'];

    // 해제할 아이템 수
    $releaseCount = $_POST['Input_releaseCount'];
    
    // $_POST['Input_userNo'] = 1;
    // $_POST['Input_count'] = 4;

    // $_POST['Input_item_0'] = 158;
    // $_POST['Input_item_1'] = 159;
    // $_POST['Input_item_2'] = 160;
    // $_POST['Input_item_3'] = 161;
    //echo $_POST['Input_item_3'];
    // $itemCount = 4;
    // $itemId[0] = 162;
    // $itemId[1] = 163;
    // $itemId[2] = 164;
    // $itemId[3] = 165;

    for($i = 0; $i < $itemCount; $i++)
    {
        $itemId[$i] = $_POST['Input_item_'.$i];
        
        $tempStr = $tempStr." useritem_no = "."'$itemId[$i]'";

        if($i < $itemCount-1)
        {
            $tempStr = $tempStr." or ";
        }
    }

    for($i =0; $i < $releaseCount; $i++)
    {
        $releaseId[$i] = $_POST['Input_released_'.$i];
        $releaseStr = $releaseStr." useritem_no = "."'$releaseId[$i]'";

        if($i < $releaseCount-1)
        {
            $releaseStr = $releaseStr." or ";
        }

    }

    // 기존 착용하고 있던 의상 해제
    $sql = "UPDATE BG_UserItem SET useritem_equip = 0 WHERE useritem_ownerid = '$userNo'";
    $result = mysqli_query($con, $sql);
    
    // 반대 성별의 상의 하의는 다시 착용해주기
    if($releaseStr != null || $releaseStr != "")
    {
        $sql = "UPDATE BG_UserItem SET useritem_equip = 1 WHERE $releaseStr";
        $result = mysqli_query($con, $sql);
    }

    if($result)
    {
        $result = null;

        $sql = "UPDATE BG_UserItem SET useritem_equip = 1 WHERE $tempStr ";
        $result = mysqli_query($con, $sql);
        
        $sql = "UPDATE BG_User SET eyeColor = '$eyeColor', lipcolor = '$lipColor', skinColor = '$skinColor', Gender = '$selGender' WHERE no = '$userNo' ";
        mysqli_query($con, $sql);

        if($result)
        {
            echo "Success";
        }
    }

    mysqli_close($con);
?>