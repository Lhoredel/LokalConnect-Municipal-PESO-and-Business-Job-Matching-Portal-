#include <iostream>
#include <vector>
#include <string>
#include <algorithm>
#include <ctime>
#include <fstream>
#include <sstream>
#include <iomanip>

using namespace std;

class User;
class JobSeeker;
class Employer;
class Job;
class Application;

string getCurrentDate() {
    time_t now = time(0);
    tm *ltm = localtime(&now);
    stringstream ss;
    ss << 1900 + ltm->tm_year << "-" 
       << setw(2) << setfill('0') << 1 + ltm->tm_mon << "-"
       << setw(2) << setfill('0') << ltm->tm_mday;
    return ss.str();
}

class User {
protected:
    string username;
    string password;
    string email;
    string fullName;
    string contactNumber;
    string userType;

public:
    User(string uname, string pwd, string em, string name, string contact, string type)
        : username(uname), password(pwd), email(em), fullName(name), contactNumber(contact), userType(type) {}

    virtual ~User() {}

    string getUsername() const { return username; }
    string getEmail() const { return email; }
    string getFullName() const { return fullName; }
    string getUserType() const { return userType; }
    string getContactNumber() const { return contactNumber; }
  
    bool authenticate(string uname, string pwd) {
        return (username == uname && password == pwd);
    }

    virtual void displayProfile() const {
        cout << "Name: " << fullName << endl;
        cout << "Email: " << email << endl;
        cout << "Contact: " << contactNumber << endl;
        cout << "User Type: " << userType << endl;
    }
};

class JobSeeker: public User {
private:
    string resume;
    vector<string> skills;
    string education;
    int experienceYears;
    vector<Application*> applications;

public:
    JobSeeker(string uname, string pwd, string em, string name, string contact)
        : User(uname, pwd, em, name, contact, "JobSeeker"), experienceYears(0) {}

    void setResume(const string& res) { resume = res; }
    void addSkill(const string& skill) { skills.push_back(skill); }
    void setEducation(const string& edu) { education = edu; }
    void setExperience(int exp) { experienceYears = exp; }

    void displayProfile() const override {
        User::displayProfile();
        cout << "Education: " << education << endl;
        cout << "Experience: " << experienceYears << " years" << endl;
        cout << "Skills: ";
        for (const auto& skill : skills) {
            cout << skill << ", ";
        }
        cout << endl;
    }

    void applyForJob(Job* job);
    void viewApplications();
    void searchJobs(const vector<Job*>& jobs, const string& keyword);
};

class Employer: public User {
private:
    string companyName;
    string companyAddress;
    string businessType;
    vector<Job*> postedJobs;

public:
    Employer(string uname, string pwd, string em, string name, string contact, string company)
        : User(uname, pwd, em, name, contact, "Employer"), companyName(company) {}

    void setCompanyAddress(const string& address) { companyAddress = address; }
    void setBusinessType(const string& type) { businessType = type; }

    void postJob(const string& title, const string& description, const string& requirements,
                 const string& salary, const string& location, int vacancies);
    void viewPostedJobs();
    void viewJobApplications(Job* job);

    string getCompanyName() const { return companyName; }
    vector<Job*>& getPostedJobs() { return postedJobs; }

    void displayProfile() const override {
        User::displayProfile();
        cout << "Company: " << companyName << endl;
        cout << "Address: " << companyAddress << endl;
        cout << "Business Type: " << businessType << endl;
    }
};

class Job {
private:
    static int nextId;
    int jobId;
    string title;
    string description;
    string requirements;
    string salary;
    string location;
    string postDate;
    int vacancies;
    Employer* employer;
    vector<Application*> applications;

public:
    Job(const string& tit, const string& desc, const string& req, 
        const string& sal, const string& loc, int vac, Employer* emp)
        : jobId(nextId++), title(tit), description(desc), requirements(req),
          salary(sal), location(loc), vacancies(vac), employer(emp) {
        postDate = getCurrentDate();
    }

    int getJobId() const { return jobId; }
    string getTitle() const { return title; }
    string getDescription() const { return description; }
    string getRequirements() const { return requirements; }
    string getSalary() const { return salary; }
    string getLocation() const { return location; }
    string getPostDate() const { return postDate; }
    int getVacancies() const { return vacancies; }
    Employer* getEmployer() const { return employer; }
    vector<Application*>& getApplications() { return applications; }

    void displayJobDetails() const {
        cout << "Job ID: " << jobId << endl;
        cout << "Title: " << title << endl;
        cout << "Company: " << employer->getCompanyName() << endl;
        cout << "Location: " << location << endl;
        cout << "Salary: " << salary << endl;
        cout << "Vacancies: " << vacancies << endl;
        cout << "Posted Date: " << postDate << endl;
        cout << "Description: " << description << endl;
        cout << "Requirements: " << requirements << endl;
    }

    void addApplication(Application* app) {
        applications.push_back(app);
    }
};

int Job::nextId = 1000;

class Application {
private:
    static int nextId;
    int applicationId;
    Job* job;
    JobSeeker* jobSeeker;
    string applicationDate;
    string status;  
public:
    Application(Job* j, JobSeeker* js)
        : applicationId(nextId++), job(j), jobSeeker(js), status("Pending") {
        applicationDate = getCurrentDate();
    }

    int getApplicationId() const { return applicationId; }
    Job* getJob() const { return job; }
    JobSeeker* getJobSeeker() const { return jobSeeker; }
    string getStatus() const { return status; }
    string getApplicationDate() const { return applicationDate; }

    void setStatus(const string& newStatus) { status = newStatus; }

    void displayApplication() const {
        cout << "Application ID: " << applicationId << endl;
        cout << "Job: " << job->getTitle() << " (" << job->getEmployer()->getCompanyName() << ")" << endl;
        cout << "Applicant: " << jobSeeker->getFullName() << endl;
        cout << "Application Date: " << applicationDate << endl;
        cout << "Status: " << status << endl;
    }
};

int Application::nextId = 1;

void JobSeeker::applyForJob(Job* job) {
    Application* newApp = new Application(job, this);
    applications.push_back(newApp);
    job->addApplication(newApp);
    cout << "Successfully applied for job: " << job->getTitle() << endl;
}

void JobSeeker::viewApplications() {
    if (applications.empty()) {
        cout << "No applications found." << endl;
        return;
    }

    cout << "Your Job Applications:" << endl;
    cout << "======================" << endl;
    for (const auto& app : applications) {
        app->displayApplication();
        cout << "------------------------" << endl;
    }
}

void JobSeeker::searchJobs(const vector<Job*>& jobs, const string& keyword) {
    cout << "Search Results for '" << keyword << "':" << endl;
    cout << "======================" << endl;
    
    bool found = false;
    for (const auto& job : jobs) {
        if (job->getTitle().find(keyword) != string::npos ||
            job->getDescription().find(keyword) != string::npos ||
            job->getRequirements().find(keyword) != string::npos) {
            job->displayJobDetails();
            cout << "------------------------" << endl;
            found = true;
        }
    }
    
    if (!found) {
        cout << "No jobs found matching your search criteria." << endl;
    }
}

void Employer::postJob(const string& title, const string& description, const string& requirements,
                      const string& salary, const string& location, int vacancies) {
    Job* newJob = new Job(title, description, requirements, salary, location, vacancies, this);
    postedJobs.push_back(newJob);
    cout << "Job posted successfully! Job ID: " << newJob->getJobId() << endl;
}

void Employer::viewPostedJobs() {
    if (postedJobs.empty()) {
        cout << "No jobs posted yet." << endl;
        return;
    }

    cout << "Your Posted Jobs:" << endl;
    cout << "=================" << endl;
    for (const auto& job : postedJobs) {
        job->displayJobDetails();
        cout << "Applications: " << job->getApplications().size() << endl;
        cout << "------------------------" << endl;
    }
}

void Employer::viewJobApplications(Job* job) {
    auto& applications = job->getApplications();
    if (applications.empty()) {
        cout << "No applications for this job yet." << endl;
        return;
    }

    cout << "Applications for Job: " << job->getTitle() << endl;
    cout << "======================" << endl;
    for (const auto& app : applications) {
        app->displayApplication();
        cout << "Applicant Details:" << endl;
        app->getJobSeeker()->displayProfile();
        cout << "------------------------" << endl;
    }
}

class PESOAdmin: public User {
private:
    vector<User*> allUsers;
    vector<Job*> allJobs;

public:
    PESOAdmin(string uname, string pwd, string em, string name, string contact)
        : User(uname, pwd, em, name, contact, "Admin") {}

    void registerUser(User* user) {
        allUsers.push_back(user);
    }

    void addJob(Job* job) {
        allJobs.push_back(job);
    }

    void viewAllJobs() {
        cout << "All Available Jobs:" << endl;
        cout << "===================" << endl;
        for (const auto& job : allJobs) {
            job->displayJobDetails();
            cout << "------------------------" << endl;
        }
    }

    void viewAllUsers() {
        cout << "Registered Users:" << endl;
        cout << "=================" << endl;
        for (const auto& user : allUsers) {
            user->displayProfile();
            cout << "------------------------" << endl;
        }
    }

    vector<Job*>& getAllJobs() { return allJobs; }
};

// Main application class
class LokalConnect {
private:
    PESOAdmin* admin;
    vector<User*> users;
    vector<Job*> allJobs;
    User* currentUser;

public:
    LokalConnect() {
        // Create admin user
        admin = new PESOAdmin("admin", "admin123", "peso@municipal.gov", "Municipal PESO", "123-456-7890");
        users.push_back(admin);
        currentUser = nullptr;
        
        // Create sample data
        initializeSampleData();
    }

    ~LokalConnect() {
        for (auto user : users) delete user;
        for (auto job : allJobs) delete job;
    }

    void initializeSampleData() {
        // Create sample employer
        Employer* emp1 = new Employer("company1", "pass123", "company1@email.com", 
                                    "Juan Dela Cruz", "09123456789", "ABC Manufacturing");
        emp1->setCompanyAddress("123 Industrial Park, Municipal City");
        emp1->setBusinessType("Manufacturing");
        users.push_back(emp1);

        // Create sample job seeker
        JobSeeker* seeker1 = new JobSeeker("seeker1", "pass123", "seeker1@email.com",
                                          "Maria Santos", "09876543210");
        seeker1->setEducation("Bachelor of Science in Information Technology");
        seeker1->setExperience(3);
        seeker1->addSkill("C++");
        seeker1->addSkill("Python");
        seeker1->addSkill("Database Management");
        users.push_back(seeker1);

        // Create sample jobs
        emp1->postJob("Software Developer", "Develop and maintain software applications", 
                     "3+ years experience in C++, Python, Database", "?25,000", "Municipal City", 2);
        emp1->postJob("Data Analyst", "Analyze business data and generate reports",
                     "2+ years experience, SQL, Excel, Analytics", "?20,000", "Municipal City", 1);

        // Add jobs to admin's list
        for (auto job : emp1->getPostedJobs()) {
            admin->addJob(job);
            allJobs.push_back(job);
        }
    }

    void showMainMenu() {
        cout << "\n=== LokalConnect: Municipal PESO Job Portal ===" << endl;
        cout << "1. Login" << endl;
        cout << "2. Register as Job Seeker" << endl;
        cout << "3. Register as Employer" << endl;
        cout << "4. View Available Jobs (Public)" << endl;
        cout << "5. Exit" << endl;
        cout << "Choose an option: ";
    }

    void showJobSeekerMenu() {
        cout << "\n=== Job Seeker Dashboard ===" << endl;
        cout << "1. View Profile" << endl;
        cout << "2. Search Jobs" << endl;
        cout << "3. View All Jobs" << endl;
        cout << "4. Apply for Job" << endl;
        cout << "5. View My Applications" << endl;
        cout << "6. Logout" << endl;
        cout << "Choose an option: ";
    }

    void showEmployerMenu() {
        cout << "\n=== Employer Dashboard ===" << endl;
        cout << "1. View Profile" << endl;
        cout << "2. Post New Job" << endl;
        cout << "3. View My Posted Jobs" << endl;
        cout << "4. View Job Applications" << endl;
        cout << "5. View All Job Seekers" << endl;
        cout << "6. Logout" << endl;
        cout << "Choose an option: ";
    }

    void showAdminMenu() {
        cout << "\n=== PESO Admin Dashboard ===" << endl;
        cout << "1. View All Jobs" << endl;
        cout << "2. View All Users" << endl;
        cout << "3. Generate Reports" << endl;
        cout << "4. Logout" << endl;
        cout << "Choose an option: ";
    }

    void registerUser() {
        string userType, username, password, email, fullName, contact;

        cout << "Register as (1-Job Seeker, 2-Employer): ";
        cin >> userType;
        cin.ignore();

        cout << "Username: "; getline(cin, username);
        cout << "Password: "; getline(cin, password);
        cout << "Email: "; getline(cin, email);
        cout << "Full Name: "; getline(cin, fullName);
        cout << "Contact Number: "; getline(cin, contact);

        User* newUser = nullptr;
        if (userType == "1") {
            newUser = new JobSeeker(username, password, email, fullName, contact);
        } else if (userType == "2") {
            string companyName;
            cout << "Company Name: "; getline(cin, companyName);
            newUser = new Employer(username, password, email, fullName, contact, companyName);
        }

        if (newUser) {
            users.push_back(newUser);
            admin->registerUser(newUser);
            cout << "Registration successful!" << endl;
        }
    }

    void login() {
        string username, password;
        cout << "Username: "; cin >> username;
        cout << "Password: "; cin >> password;

        for (auto user : users) {
            if (user->authenticate(username, password)) {
                currentUser = user;
                cout << "Login successful! Welcome, " << user->getFullName() << endl;
                return;
            }
        }
        cout << "Invalid username or password!" << endl;
    }

    void run() {
        int choice;
        do {
            showMainMenu();
            cin >> choice;
            cin.ignore();

            switch (choice) {
                case 1:
                    login();
                    if (currentUser) {
                        if (currentUser->getUserType() == "JobSeeker") {
                            jobSeekerSession();
                        } else if (currentUser->getUserType() == "Employer") {
                            employerSession();
                        } else if (currentUser->getUserType() == "Admin") {
                            adminSession();
                        }
                    }
                    break;
                case 2:
                case 3:
                    registerUser();
                    break;
                case 4:
                    admin->viewAllJobs();
                    break;
                case 5:
                    cout << "Thank you for using LokalConnect!" << endl;
                    break;
                default:
                    cout << "Invalid choice!" << endl;
            }
        } while (choice != 5);
    }

    void jobSeekerSession() {
        JobSeeker* seeker = dynamic_cast<JobSeeker*>(currentUser);
        int choice;
        
        do {
            showJobSeekerMenu();
            cin >> choice;
            cin.ignore();

            switch (choice) {
                case 1:
                    seeker->displayProfile();
                    break;
                case 2: {
                    string keyword;
                    cout << "Enter search keyword: "; getline(cin, keyword);
                    seeker->searchJobs(allJobs, keyword);
                    break;
                }
                case 3:
                    admin->viewAllJobs();
                    break;
                case 4: {
                    int jobId;
                    cout << "Enter Job ID to apply: "; cin >> jobId;
                    cin.ignore();
                    
                    Job* targetJob = nullptr;
                    for (auto job : allJobs) {
                        if (job->getJobId() == jobId) {
                            targetJob = job;
                            break;
                        }
                    }
                    
                    if (targetJob) {
                        seeker->applyForJob(targetJob);
                    } else {
                        cout << "Job not found!" << endl;
                    }
                    break;
                }
                case 5:
                    seeker->viewApplications();
                    break;
                case 6:
                    currentUser = nullptr;
                    cout << "Logged out successfully!" << endl;
                    break;
                default:
                    cout << "Invalid choice!" << endl;
            }
        } while (choice != 6);
    }

    void employerSession() {
        Employer* employer = dynamic_cast<Employer*>(currentUser);
        int choice;
        
        do {
            showEmployerMenu();
            cin >> choice;
            cin.ignore();

            switch (choice) {
                case 1:
                    employer->displayProfile();
                    break;
                case 2: {
                    string title, description, requirements, salary, location;
                    int vacancies;
                    
                    cout << "Job Title: "; getline(cin, title);
                    cout << "Description: "; getline(cin, description);
                    cout << "Requirements: "; getline(cin, requirements);
                    cout << "Salary: "; getline(cin, salary);
                    cout << "Location: "; getline(cin, location);
                    cout << "Vacancies: "; cin >> vacancies;
                    cin.ignore();
                    
                    employer->postJob(title, description, requirements, salary, location, vacancies);
                    
                    // Add to global job list
                    auto& newJobs = employer->getPostedJobs();
                    allJobs.push_back(newJobs.back());
                    admin->addJob(newJobs.back());
                    break;
                }
                case 3:
                    employer->viewPostedJobs();
                    break;
                case 4: {
                    int jobId;
                    cout << "Enter Job ID to view applications: "; cin >> jobId;
                    cin.ignore();
                    
                    Job* targetJob = nullptr;
                    for (auto job : employer->getPostedJobs()) {
                        if (job->getJobId() == jobId) {
                            targetJob = job;
                            break;
                        }
                    }
                    
                    if (targetJob) {
                        employer->viewJobApplications(targetJob);
                    } else {
                        cout << "Job not found!" << endl;
                    }
                    break;
                }
                case 5:
                    // View all job seekers (simplified)
                    cout << "Registered Job Seekers:" << endl;
                    for (auto user : users) {
                        if (user->getUserType() == "JobSeeker") {
                            user->displayProfile();
                            cout << "------------------------" << endl;
                        }
                    }
                    break;
                case 6:
                    currentUser = nullptr;
                    cout << "Logged out successfully!" << endl;
                    break;
                default:
                    cout << "Invalid choice!" << endl;
            }
        } while (choice != 6);
    }

    void adminSession() {
        int choice;
        
        do {
            showAdminMenu();
            cin >> choice;
            cin.ignore();

            switch (choice) {
                case 1:
                    admin->viewAllJobs();
                    break;
                case 2:
                    admin->viewAllUsers();
                    break;
                case 3:
                    generateReports();
                    break;
                case 4:
                    currentUser = nullptr;
                    cout << "Logged out successfully!" << endl;
                    break;
                default:
                    cout << "Invalid choice!" << endl;
            }
        } while (choice != 4);
    }

    void generateReports() {
        cout << "\n=== PESO Reports ===" << endl;
        cout << "Total Registered Users: " << users.size() << endl;
        cout << "Total Available Jobs: " << allJobs.size() << endl;
        
        int jobSeekers = 0, employers = 0;
        int totalApplications = 0;
        
        for (auto user : users) {
            if (user->getUserType() == "JobSeeker") jobSeekers++;
            else if (user->getUserType() == "Employer") employers++;
        }
        
        for (auto job : allJobs) {
            totalApplications += job->getApplications().size();
        }
        
        cout << "Job Seekers: " << jobSeekers << endl;
        cout << "Employers: " << employers << endl;
        cout << "Total Job Applications: " << totalApplications << endl;
    }
};

int main() {
    LokalConnect portal;
    portal.run();
    return 0;
}
