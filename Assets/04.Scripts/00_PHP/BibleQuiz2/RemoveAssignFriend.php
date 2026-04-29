<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $userFriendNo = $_POST['Input_UserFriendNo'];

    $sql = "UPDATE BG_UserFriend SET userfriend_deskindex = -1 WHERE userfriend_no = '$userFriendNo' AND userfriend_ownerid = '$userNo' ";
    $result = mysqli_query($con, $sql);
    
    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>