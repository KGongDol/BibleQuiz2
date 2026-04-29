<?php
    include("dbconn.php");

    // BG_User 테이블의 id 컬럼 크기를 VARCHAR(255)로 변경
    $sql = "ALTER TABLE BG_User MODIFY id VARCHAR(255)";
    
    if (mysqli_query($con, $sql)) {
        echo "Table BG_User altered successfully";
    } else {
        echo "Error altering table: " . mysqli_error($con);
    }

    mysqli_close($con);
?>