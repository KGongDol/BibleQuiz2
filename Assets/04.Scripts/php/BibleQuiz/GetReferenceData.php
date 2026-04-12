<?php 
    include("../dbconn.php");

    $sql = "SELECT * FROM BG_Reference";
    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i<$count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }
    
    if($result)
    {
        $JSON['data'] = $row;
        $JSON['data']['count'] = $count;
        $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
        echo $output;
        echo "\n";
        echo "Success";
    }

    mysqli_close($con);
?>