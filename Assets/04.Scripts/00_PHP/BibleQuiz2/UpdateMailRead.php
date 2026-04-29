<?php
    
    include("../dbconn.php");
    
    $mailNo = $_POST['Input_MailNo'];
    $userNo = $_POST['Input_UserNo'];

    $talent = $_POST['Input_Talent'];
    $heart = $_POST['Input_Heart'];

    $clothCount = 0;
    $friendCount = 0;
    if($_POST['Input_ClothCount'] != null)
    {
        $clothCount = $_POST['Input_ClothCount'];
    }

    if($_POST['Input_FriendCount'] != null)
    {
        $friendCount = $_POST['Input_FriendCount'];
    }

    for($i = 0; $i < $clothCount; $i++)
    {
        $cloth[$i] = $_POST['Input_Cloth_'.$i];
    }

    for($i = 0; $i < $friendCount; $i++)
    {
        $friend[$i] = $_POST['Input_Friend_'.$i];        
    }

    $sql = "UPDATE BG_Mail SET mail_read = 1 WHERE mail_no = '$mailNo' ";
    $result = mysqli_query($con, $sql);

    if($result != null)
    {
        $sql = "UPDATE BG_User SET talent = talent + '$talent', heart = heart + '$heart' WHERE no = '$userNo' ";
        $userResult = mysqli_query($con,$sql);

        // 옷 업데이트
        for($i =0; $i< $clothCount; $i++)
        {
            $clothId = $cloth[$i];
            // 이미 유저가 해당 아이템을 가지고 있는지 검사
            $sql = "SELECT * FROM BG_UserItem WHERE useritem_itemid = '$clothId' AND useritem_ownerid = '$userNo'";
            $result = mysqli_query($con, $sql);
            $isExistCloth = mysqli_num_rows($result);
            if($isExistCloth > 0)
            {
                // 유저가 이미 해당 아이템을 가지고 있음
                continue;
            }
            else
            {
                // 유저가 해당 아이템을 가지고 있지 않다면...
                $sql = "INSERT INTO BG_UserItem SET useritem_itemid = '$clothId', useritem_ownerid ='$userNo', useritem_equip = 0 ";
                mysqli_query($con, $sql);
            }
        }

        // 친구 업데이트
        for($i = 0; $i < $friendCount; $i++)
        {
            $friendId = $friend[$i];
            // 유저가 이미 해당 친구를 가지고 있는지 검사
            $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_friendid ='$friendId' AND userfriend_ownerid ='$userNo'";
            $result =mysqli_query($con, $sql);
            $isExistFriend = mysqli_num_rows($result);
            if($isExistFriend > 0)
            {
                // 유저가 이미 해당 친구를 가지고 있음
                continue;
            }
            else
            {
                // 유저가 해당 친구를 가지고 있지 않다면...
                $sql= "INSERT INTO BG_UserFriend SET userfriend_friendid ='$friendId', userfriend_ownerid = '$userNo', userfriend_level = 1, userfriend_deskindex = -1 ";
                mysqli_query($con, $sql);
            }
        }
    }

    echo "Success";
?>