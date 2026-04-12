<?php

    include("../dbconn.php");

    $sql = "SELECT * FROM BG_QuizSA ORDER BY level ASC";
    $result = mysqli_query($con, $sql);
    $count  = mysqli_num_rows($result);

    if($count < 1 || !$result)
    {
        die("DB is Empty");
    }

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['QuizList'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Get_Quiz_Success";
    mysqli_close($con);

?>