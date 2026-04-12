<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $friendNo = $_POST['Input_FriendNo'];
    $price = $_POST['Input_Price'];
    $payment = $_POST['Input_Payment'];

    $sql = "SELECT * FROM BG_User WHERE no = '$userNo' ";
    $result= mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $userTalent = $row['talent'];
    $userHeart = $row['heart'];

    if($payment == 0)
    {
        if($userTalent < $price)
        {
            exit();
            mysqli_close($con);
        }
        else
        {
            $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_no = '$friendNo' ";
            $result = mysqli_query($con,$sql);
            $row = mysqli_fetch_assoc($result);
            $curLevel = $row['userfriend_level'];
            $nextLevel = $curLevel + 1;

            $sql = "UPDATE BG_UserFriend SET userfriend_level = '$nextLevel' WHERE userfriend_no = '$friendNo' ";
            $updateResult = mysqli_query($con, $sql);
            if($updateResult != null)
            {
                $newUserTalent = $userTalent - $price;
                $sql = "UPDATE BG_User SET talent = '$newUserTalent' WHERE no = '$userNo'";
                $userResult = mysqli_query($con, $sql);

                if($userResult != null)
                {
                    echo "Success";
                    mysqli_close($con);
                    exit();
                }
            }
        }
    }
    else if($payment == 1)
    {
        if($userHeart < $price)
        {
            exit();
            mysqli_close($con);
        }
        else
        {
            $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_no = '$friendNo' ";
            $result = mysqli_query($con,$sql);
            $row = mysqli_fetch_assoc($result);
            $curLevel = $row['userfriend_level'];
            $nextLevel = $curLevel + 1;

            $sql = "UPDATE BG_UserFriend SET userfriend_level = '$nextLevel' WHERE userfriend_no = '$friendNo' ";
            $updateResult = mysqli_query($con, $sql);

            if($updateResult != null)
            {
                $newUserHeart = $userHeart - $price;
                $sql = "UPDATE BG_User SET heart = '$newUserHeart' WHERE no = '$userNo'";
                $userResult = mysqli_query($con, $sql);

                if($userResult != null)
                {
                    echo "Success";
                    mysqli_close($con);
                    exit();
                }
            }
        }
    }
?>