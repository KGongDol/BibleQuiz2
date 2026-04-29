<?php
    include('../dbconn.php');

    $userNo = $_POST['Input_UserNo'];
    $friendId = $_POST['Input_FriendId'];

    $sql = "INSERT INTO BG_UserFriend SET userfriend_friendid ='$friendId', userfriend_ownerid = '$userNo', userfriend_level = 1, userfriend_deskindex = -1 ";
    $result = mysqli_query($con, $sql);

    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>