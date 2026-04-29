<?php
    include("../dbconn.php");

    $nickname = $_POST['Input_NickName'];
    $sql = "SELECT * FROM BG_User WHERE nickname = '$nickname' ";
    $result = mysqli_query($con,$sql);
    $row = mysqli_fetch_assoc($result);

    $ownerId = $row['no'];

    $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_ownerid = '$ownerId' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $friendList[$i] = mysqli_fetch_assoc($result);
    }
    
    if($friendList != null)
    {
        $JSON['data'] = $friendList;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "\n";
        echo "Success";
    }

    mysqli_close($con);
?> 