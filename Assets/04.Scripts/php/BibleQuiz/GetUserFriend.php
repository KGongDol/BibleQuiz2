<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];

    $sql = "SELECT * FROM BG_UserFriend WHERE userfriend_ownerid = '$userNo' ";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i =0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }
    
    if($row != null || $count == 0)
    {
        $JSON['data'] = $row;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "\n";
        echo "Success";
    }

    mysqli_close($con);
?>