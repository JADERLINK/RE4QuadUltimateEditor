using GuiControl.Controls;
using System;

namespace Archives.AProject
{
    public static class ProjectManager
    {
        public static void RemoveSelectedProject()
        {
            if (SceneManager.SelectedProject != null)
            {
                SceneManager.ProjectsDic.Remove(SceneManager.SelectedProject.ProjectID);
                SceneManager.SelectedProject = null;
                Viewport3D.UpdateSceneGL();
            }
        }

        public static void AddNewProjectDefault() 
        {
            var defaultProject = new ProjectContainer((ProjectOrigin.NewEmptyProject, ProjectVersion.ALL_VERSION));
            defaultProject.ProjectName = "Default Project";
            SceneManager.SelectedProject = defaultProject;
            SceneManager.ProjectsDic.Add(defaultProject.ProjectID, defaultProject);
        }

        private static void AddNewProject(ProjectVersion version) 
        {
            var project = new ProjectContainer((ProjectOrigin.NewEmptyProject, version));
            project.ProjectName += $" |{DateTime.Now:HH:mm:ss}|";
            SceneManager.SelectedProject = project;
            SceneManager.ProjectsDic.Add(project.ProjectID, project);
            Viewport3D.UpdateSceneGL();
        }

        public static void AddNewProject_ALL_VERSION()
        {
            AddNewProject(ProjectVersion.ALL_VERSION);
        }

        public static void AddNewProject_V2007_PS2()
        {
            AddNewProject(ProjectVersion.V2007_PS2);
        }

        public static void AddNewProject_UHD_VR()
        {
            AddNewProject(ProjectVersion.UHD_VR);
        }

        public static void AddNewProject_PS4_NS()
        {
            AddNewProject(ProjectVersion.PS4_NS);
        }

        public static void AddNewProject_BIG_ENDIAN()
        {
            AddNewProject(ProjectVersion.BIG_ENDIAN);
        }
    }
}
