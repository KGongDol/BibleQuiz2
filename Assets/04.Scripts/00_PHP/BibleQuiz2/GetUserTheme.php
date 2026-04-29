<?php 
    include("../dbconn.php");

    $userId = $_POST['Input_userId'];

    $sql = "SELECT no FROM BG_User WHERE id = '$userId'";
    $result = mysqli_query($con,$sql);
    $row =mysqli_fetch_assoc($result);
    $userNo = $row['no'];

    $sql = "SELECT * FROM BG_UserTheme WHERE usertheme_ownerid = '$userNo'";
    $result =mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $row2[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['data'] = $row2;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>