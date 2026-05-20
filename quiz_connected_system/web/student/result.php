<?php require '../config/db.php'; require '../partials.php'; require_student(); $score=(int)($_GET['score']??0); $total=(int)($_GET['total']??0); html_start('Result'); ?>
<div class="hero text-center"><h1 class="fw-bold">Your Score</h1><div class="display-1 fw-bold"><?=$score?>/<?=$total?></div><p>Saved to the shared database and visible in both web and desktop app.</p><a class="btn btn-light pill" href="dashboard.php">Take Another Quiz</a></div>
<?php html_end(); ?>
