<?php
    include("../dbconn.php");

    $sql = "SELECT * FROM BG_Category";
    $result = mysqli_query($con, $sql);
    $count  = mysqli_num_rows($result);

    if($count < 1 || !$result)
        die("DB is Empty");

    for($i = 0; $i<$count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }
    
    $json['CategoryList'] = $row;
    $output = json_encode($json, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "GetCategoryListRequestSuccess";
    mysqli_close($con);
?>