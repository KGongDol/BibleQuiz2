<?php
    
    include("../dbconn.php");

    $num = $_POST['Input_num'];
    $sql = "DELETE FROM BG_QuizSA WHERE no = '$num'";
    $result = mysqli_query($con, $sql);

    if($result)
    {
        echo "Delete Quiz From DB Success";
        mysqli_close($con);
    }
?> 