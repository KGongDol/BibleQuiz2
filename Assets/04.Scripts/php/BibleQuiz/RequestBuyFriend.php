<?php
    include('../dbconn.php');

    $userNo = $_POST['Input_UserNo'];
    $userId = $_POST['Input_UserId'];
    $friendNo = $_POST['Input_FriendNo'];

    // User Data --------------
    $sql = "SELECT * FROM BG_User WHERE id = '$userId' AND no = '$userNo'";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $userTalent = $row['talent'];
    $userHeart = $row['heart'];
    // User Data --------------


    // Friend Data -------------
    $sql = "SELECT * FROM BG_Friend WHERE friend_no = '$friendNo' ";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $price = $row['friend_price'];
    $payment = $row['friend_payment'];
    // Friend Data -------------

    if($payment == 0)
    {
        if($userTalent < $price)
        {
            mysqli_close($con);
            exit();
        }
        else
        {
            // Add UserFriend
            $sql = "INSERT INTO BG_UserFriend SET userfriend_friendid = '$friendNo', userfriend_ownerid = '$userNo', userfriend_level = 1, userfriend_deskindex = -1";
            $buyResult = mysqli_query($con, $sql);
            if($buyResult != null)
            {
                $newUserTalent = $userTalent - $price;
                $sql = "UPDATE BG_User SET talent = '$newUserTalent' WHERE no = '$userNo' AND id = '$userId' ";
                $userResult = mysqli_query($con,$sql);

                if($userResult != null)
                {
                    echo "Success";
                }
            }
        }
    }
    else if($payment == 1 )
    {
        if($userHeart < $price)
        {
            mysqli_close($con);
            exit();
        }
        else
        {
            // Add UserFriend
            $sql = "INSERT INTO BG_UserFriend SET userfriend_friendid = '$friendNo', userfriend_ownerid = '$userNo', userfriend_level = 1, userfriend_deskindex = -1";
            $buyResult = mysqli_query($con, $sql);
            if($buyResult != null)
            {
                $newUserHeart = $userHeart - $price;
                $sql = "UPDATE BG_User SET heart = '$newUserHeart' WHERE no = '$userNo' AND id = '$userId' ";
                $userResult = mysqli_query($con, $sql);

                if($userResult != null)
                {
                    echo "Success";
                }
            }
        }
    }
?>