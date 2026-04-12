<?php
    include("../dbconn.php");
    $rank = $_POST['Input_Rank'];

    $sql = "SELECT nickname FROM BG_User ORDER BY weeklyScore DESC LIMIT 3";
    $result =mysqli_query($con,$sql);

    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        if(($rank-1) == $i)
        {
            $row = mysqli_fetch_assoc($result);
        }
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON,JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>